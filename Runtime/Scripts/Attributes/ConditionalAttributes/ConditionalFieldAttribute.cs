using System;
using UnityEngine;

namespace EditorAttributes
{
    public enum ConditionType
    {
        AND,
        OR,
        NAND,
        NOR
    }

    public enum ConditionResult
    {
        ShowHide,
        EnableDisable
    }

    /// <summary>
    /// Attribute to show/hide or disable/enable a field based on a bunch of conditions.
    /// </summary>
    public class ConditionalFieldAttribute : PropertyAttribute
    {
        public string[] ConditionNames { get; private set; }
        public int[] EnumValues { get; private set; }
        public bool[] NegatedValues { get; private set; }

        public ConditionType ConditionType { get; private set; }
        public ConditionResult ConditionResult { get; private set; }

        /// <summary>
        /// Attribute to show/hide or disable/enable a field based on a bunch of conditions.
        /// </summary>
        /// <param name="conditionType">How to evaluate the the specified conditions</param>
        /// <param name="conditionNames">The names of the conditions to evaluate</param>
        public ConditionalFieldAttribute(ConditionType conditionType, params string[] conditionNames) : base(true)
        {
            ConditionNames = conditionNames;
            ConditionType = conditionType;
        }

        /// <summary>
        /// Attribute to show/hide or disable/enable a field based on a bunch of conditions.
        /// </summary>
        /// <param name="conditionType">How to evaluate the the specified conditions</param>
        /// <param name="enumValues">The values of the enum to check, passed in the order of the conditions</param>
        /// <param name="conditionNames">The names of the conditions to evaluate</param>
        public ConditionalFieldAttribute(ConditionType conditionType, object[] enumValues, params string[] conditionNames) : this(conditionType, conditionNames) => EnumValues = Array.ConvertAll(enumValues, Convert.ToInt32);

        /// <summary>
        /// Attribute to show/hide or disable/enable a field based on a bunch of conditions.
        /// </summary>
        /// <param name="conditionType">How to evaluate the the specified conditions</param>
        /// <param name="conditionResult">What happens to the property when the condition evaluates to true</param>
        /// <param name="conditionNames">The names of the conditions to evaluate</param>
        public ConditionalFieldAttribute(ConditionType conditionType, ConditionResult conditionResult, params string[] conditionNames) : this(conditionType, conditionNames) => ConditionResult = conditionResult;

        /// <summary>
        /// Attribute to show/hide or disable/enable a field based on a bunch of conditions.
        /// </summary>
        /// <param name="conditionType">How to evaluate the the specified conditions</param>
        /// <param name="conditionResult">What happens to the property when the condition evaluates to true</param>
        /// <param name="enumValues">The values of the enum to check, passed in the order of the conditions</param>
        /// <param name="conditionNames">The names of the conditions to evaluate</param>
        public ConditionalFieldAttribute(ConditionType conditionType, ConditionResult conditionResult, object[] enumValues, params string[] conditionNames) : this(conditionType, conditionResult, conditionNames) => EnumValues = Array.ConvertAll(enumValues, Convert.ToInt32);

        /// <summary>
        /// Attribute to show/hide or disable/enable a field based on a bunch of conditions.
        /// </summary>
        /// <param name="conditionType">How to evaluate the the specified conditions</param>
        /// <param name="negatedValues">Specify which conditions to negate</param>
        /// <param name="conditionNames">The names of the conditions to evaluate</param>
        public ConditionalFieldAttribute(ConditionType conditionType, bool[] negatedValues, params string[] conditionNames) : this(conditionType, conditionNames) => NegatedValues = negatedValues;

        /// <summary>
        /// Attribute to show/hide or disable/enable a field based on a bunch of conditions.
        /// </summary>
        /// <param name="conditionType">How to evaluate the the specified conditions</param>
        /// <param name="enumValues">The values of the enum to check, passed in the order of the conditions</param>
        /// <param name="negatedValues">Specify which conditions to negate</param>
        /// <param name="conditionNames">The names of the conditions to evaluate</param>
        public ConditionalFieldAttribute(ConditionType conditionType, object[] enumValues, bool[] negatedValues, params string[] conditionNames) : this(conditionType, negatedValues, conditionNames) => EnumValues = Array.ConvertAll(enumValues, Convert.ToInt32);

        /// <summary>
        /// Attribute to show/hide or disable/enable a field based on a bunch of conditions.
        /// </summary>
        /// <param name="conditionType">How to evaluate the the specified conditions</param>
        /// <param name="negatedValues">Specify which conditions to negate</param>
        /// <param name="conditionResult">What happens to the property when the condition evaluates to true</param>
        /// <param name="conditionNames">The names of the conditions to evaluate</param>
        public ConditionalFieldAttribute(ConditionType conditionType, ConditionResult conditionResult, bool[] negatedValues, params string[] conditionNames) : this(conditionType, conditionResult, conditionNames) => NegatedValues = negatedValues;

        /// <summary>
        /// Attribute to show/hide or disable/enable a field based on a bunch of conditions.
        /// </summary>
        /// <param name="conditionType">How to evaluate the the specified conditions</param>
        /// <param name="conditionResult">What happens to the property when the condition evaluates to true</param>
        /// <param name="enumValues">The values of the enum to check, passed in the order of the conditions</param>
        /// <param name="negatedValues">Specify which conditions to negate</param>
        /// <param name="conditionNames">The names of the conditions to evaluate</param>
        public ConditionalFieldAttribute(ConditionType conditionType, ConditionResult conditionResult, object[] enumValues, bool[] negatedValues, params string[] conditionNames) : this(conditionType, conditionResult, negatedValues, conditionNames) => EnumValues = Array.ConvertAll(enumValues, Convert.ToInt32);
    }
}
