using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace EditorTools.Core
{
    /// <summary>
    /// Finds and safely calls project methods marked with one of the package's attributes.
    /// </summary>
    internal static class AttributedMethods
    {
        public static List<MethodInfo> FindStaticParameterless<TAttribute>() where TAttribute : Attribute =>
            Find<TAttribute>(IsStaticParameterless, "it must be static and have no parameters");

        public static List<MethodInfo> FindStatic<TAttribute>() where TAttribute : Attribute =>
            Find<TAttribute>(IsStatic, "it must be static and not generic");

        public static bool TryInvoke(MethodInfo method, object[] arguments = null)
        {
            try
            {
                method.Invoke(null, arguments);
                return true;
            }
            catch (TargetInvocationException exception)
            {
                Debug.LogException(exception.InnerException ?? exception);
                return false;
            }
        }

        public static string Describe(MethodInfo method) => $"{method.DeclaringType?.FullName}.{method.Name}";

        internal static bool IsStaticParameterless(MethodInfo method) =>
            IsStatic(method) && method.GetParameters().Length == 0;

        private static bool IsStatic(MethodInfo method) => method.IsStatic && !method.ContainsGenericParameters;

        private static List<MethodInfo> Find<TAttribute>(Func<MethodInfo, bool> isValid, string requirement) where TAttribute : Attribute
        {
            var methods = TypeCache.GetMethodsWithAttribute<TAttribute>();
            foreach (var invalid in methods.Where(method => !isValid(method)))
                Debug.LogError($"[Editor Tools] [{AttributeName<TAttribute>()}] {Describe(invalid)} is skipped: {requirement}.");

            return methods.Where(isValid).ToList();
        }

        private static string AttributeName<TAttribute>() =>
            typeof(TAttribute).Name.Replace(nameof(Attribute), "");
    }
}
