using System;
using System.Collections.Generic;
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
        public static List<MethodInfo> FindStaticParameterless<TAttribute>() where TAttribute : Attribute
        {
            var methods = new List<MethodInfo>();
            foreach (var method in TypeCache.GetMethodsWithAttribute<TAttribute>())
            {
                if (IsStaticParameterless(method))
                    methods.Add(method);
                else
                    Debug.LogError($"[Editor Tools] [{AttributeName<TAttribute>()}] {Describe(method)} is skipped: it must be static and have no parameters.");
            }

            return methods;
        }

        public static bool TryInvoke(MethodInfo method)
        {
            try
            {
                method.Invoke(null, null);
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
            method.IsStatic && !method.ContainsGenericParameters && method.GetParameters().Length == 0;

        private static string AttributeName<TAttribute>() =>
            typeof(TAttribute).Name.Replace(nameof(Attribute), "");
    }
}
