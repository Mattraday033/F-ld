using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace Ink.Runtime
{
    /// <summary>
    /// Finds the C# variable that an ink expression such as {QuestNameList.foodShortageQuestTitle} refers to.
    /// The compiler uses it to check that the variable exists, and the running story uses it to read live values.
    /// See Docs/InkCSharpVariables.md.
    /// </summary>
    public static class CSharpVariables
    {
        // This library can't reference the game's assembly, so it's found by name among the loaded ones.
        public const string gameAssemblyName = "Assembly-CSharp";

        public enum Kind
        {
            Missing,
            // const or enum value: the compiler writes the value into the story
            Constant,
            // static field or property: read again every time the line runs
            Live
        }

        public class Resolution
        {
            public Kind kind;
            public object constantValue;
            public MemberInfo member;

            // Only set when kind is Missing
            public string error;

            // Changes whenever ink that uses this variable needs recompiling
            public string signature;
        }

        /// <summary>
        /// Never runs any of the game's code (static initialisers included), so it's safe off the main thread.
        /// </summary>
        public static Resolution Resolve (string path)
        {
            lock (_resolved) {
                Resolution resolution;
                if (_resolved.TryGetValue (path, out resolution))
                    return resolution;

                resolution = ResolveUncached (path);

                // The game's assembly may simply not be loaded yet, so failures are looked up again
                if (resolution.kind != Kind.Missing)
                    _resolved [path] = resolution;

                return resolution;
            }
        }

        /// <summary>
        /// Current value of a C# variable. Throws a StoryException if it can't be read.
        /// </summary>
        public static Value ReadLive (string path)
        {
            var resolution = Resolve (path);
            if (resolution.kind == Kind.Missing)
                throw new StoryException (resolution.error);

            object value = resolution.constantValue;
            if (resolution.kind == Kind.Live) {
                try {
                    var field = resolution.member as FieldInfo;
                    value = field != null ? field.GetValue (null) : ((PropertyInfo)resolution.member).GetValue (null, null);
                } catch (Exception e) {
                    var cause = e.InnerException ?? e;
                    throw new StoryException ("Reading C# variable '" + path + "' failed: " + cause.GetType ().Name + ": " + cause.Message);
                }
            }

            if (value is Enum)
                value = value.ToString ();

            return Value.Create (value ?? "");
        }

        static Resolution ResolveUncached (string path)
        {
            var assembly = FindGameAssembly ();
            if (assembly == null)
                return Missing ("Can't look up '" + path + "' because the C# assembly " + gameAssemblyName + " isn't loaded");

            var parts = path.Split ('.');

            // Leading parts may be a namespace, so try each length until one names a class
            Type type = null;
            int next = 1;
            for (; next < parts.Length; next++) {
                type = assembly.GetType (string.Join (".", parts, 0, next));
                if (type != null)
                    break;
            }

            if (type == null) {
                var className = string.Join (".", parts, 0, parts.Length - 1);
                return Missing ("Could not find '" + path + "': there's no C# class named '" + className + "', and no ink knot, stitch or list item with that name");
            }

            // Everything between the class and the final part must be a nested class
            for (; next < parts.Length - 1; next++) {
                var nested = type.GetNestedType (parts [next], BindingFlags.Public | BindingFlags.NonPublic);
                if (nested == null)
                    return Missing ("C# class '" + type.Name + "' has no nested class '" + parts [next] + "'. Ink can only read static variables, not variables of another object");

                if (nested.IsNestedPrivate || nested.IsNestedFamily || nested.IsNestedFamANDAssem)
                    return Missing ("C# class '" + type.Name + "." + nested.Name + "' is private or protected, so ink can't read it");

                type = nested;
            }

            return ResolveMember (type, parts [parts.Length - 1]);
        }

        static Resolution ResolveMember (Type type, string name)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
                                       BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly;

            string fullName = type.Name + "." + name;

            for (var declaringType = type; declaringType != null; declaringType = declaringType.BaseType) {

                var field = declaringType.GetField (name, flags);
                if (field != null) {
                    if (field.IsPrivate || field.IsFamily || field.IsFamilyAndAssembly)
                        return Missing ("C# variable '" + fullName + "' is private or protected, so ink can't read it");

                    if (!field.IsStatic)
                        return Missing ("C# variable '" + fullName + "' isn't static, so ink can't read it");

                    return field.IsLiteral ? Constant (field, fullName) : Live (field, field.FieldType, fullName);
                }

                PropertyInfo property = null;
                foreach (var candidate in declaringType.GetProperties (flags)) {
                    if (candidate.Name == name && candidate.GetIndexParameters ().Length == 0)
                        property = candidate;
                }

                if (property != null) {
                    var getter = property.GetGetMethod (nonPublic: true);
                    if (getter == null)
                        return Missing ("C# property '" + fullName + "' has no getter, so ink can't read it");

                    if (getter.IsPrivate || getter.IsFamily || getter.IsFamilyAndAssembly)
                        return Missing ("C# property '" + fullName + "' is private or protected, so ink can't read it");

                    if (!getter.IsStatic)
                        return Missing ("C# property '" + fullName + "' isn't static, so ink can't read it");

                    return Live (property, property.PropertyType, fullName);
                }

                if (declaringType.GetMember (name, MemberTypes.Method, flags).Length > 0)
                    return Missing ("'" + fullName + "' is a C# method. Ink can only read variables, so add a static property that returns its value");
            }

            return Missing ("C# " + (type.IsEnum ? "enum" : "class") + " '" + type.Name + "' has no member '" + name + "'");
        }

        static Resolution Constant (FieldInfo field, string fullName)
        {
            if (!IsSupported (field.FieldType))
                return UnsupportedType (field.FieldType, fullName);

            var value = field.GetRawConstantValue ();

            if (field.FieldType.IsEnum) {
                // Two enum names can share a number, so an enum's own member keeps the name that was written
                value = field.DeclaringType == field.FieldType ? field.Name : Enum.ToObject (field.FieldType, value).ToString ();
            }

            value = value ?? "";

            return new Resolution {
                kind = Kind.Constant,
                constantValue = value,
                member = field,
                signature = "constant:" + value.GetType ().Name + ":" + Convert.ToString (value, CultureInfo.InvariantCulture)
            };
        }

        static Resolution Live (MemberInfo member, Type valueType, string fullName)
        {
            if (!IsSupported (valueType))
                return UnsupportedType (valueType, fullName);

            return new Resolution {
                kind = Kind.Live,
                member = member,
                signature = "live:" + valueType.FullName
            };
        }

        static bool IsSupported (Type type)
        {
            return type == typeof(string) || type == typeof(int) || type == typeof(float) || type == typeof(bool) || type.IsEnum;
        }

        static Resolution UnsupportedType (Type type, string fullName)
        {
            return Missing ("C# variable '" + fullName + "' has the type " + type.Name + ". Ink can only read string, int, float, bool and enum variables");
        }

        static Resolution Missing (string error)
        {
            return new Resolution { kind = Kind.Missing, error = error, signature = "missing" };
        }

        static Assembly FindGameAssembly ()
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies ()) {
                if (assembly.GetName ().Name == gameAssemblyName)
                    return assembly;
            }
            return null;
        }

        static readonly Dictionary<string, Resolution> _resolved = new Dictionary<string, Resolution> ();
    }
}
