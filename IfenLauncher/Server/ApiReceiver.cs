using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IfenLauncher.Services; // <-- Add this for AppSettings

namespace IfenLauncher.Server
{
    public class ApiReceiver
    {
        [Serializable]
        public enum InputField
        {
            In1, In2, In3, In4, In5, In6, In7, In8, Inkey
        }

        [Serializable]
        public enum ConditionField
        {
            GT, LT, EQ, NEQ, GTE, LTE
        }

        public InputField inputField = InputField.In5;
        public ConditionField conditionField;
        public float threshold;

        public Input input;
        public float inputValue;
        public bool isRelaxTime = false;
        private static ApiReceiver Instance;

        public static T ParseEnum<T>(string value)
        {
            return (T)Enum.Parse(typeof(T), value, true);
        }

        public static ApiReceiver GetInstance()
        {
            if (Instance == null)
            {
                Instance = new ApiReceiver();
                return Instance;
            }
            else return Instance;
        }

        private ApiReceiver()
        {
            Console.WriteLine("ApiReceiver Instantiated!");

            UpdateValues(AppSettings.ThresholdValue, AppSettings.InputIndex, AppSettings.ConditionIndex);

            input = Input.GetInstance();

            Console.WriteLine(conditionField);
            Console.WriteLine(inputField);
            Console.WriteLine(threshold);
        }

        public void UpdateValues(float threshold, int inputIndex, int conditionIndex)
        {
            this.threshold = threshold;

            conditionField = ParseEnum<ConditionField>(SettingsVariables.conditions[conditionIndex]);
            inputField = ParseEnum<InputField>(SettingsVariables.inputs[inputIndex]);

            AppSettings.ThresholdValue = threshold;
            AppSettings.InputIndex = inputIndex;
            AppSettings.ConditionIndex = conditionIndex;
        }


        public void Update()
        {
            UpdateInputValues();
        }


        private void UpdateInputValues()
        {
            switch (inputField)
            {
                case InputField.In1:
                    inputValue = input.In1;
                    break;

                case InputField.In2:
                    inputValue = input.In2;
                    break;

                case InputField.In3:
                    inputValue = input.In3;
                    break;

                case InputField.In4:
                    inputValue = input.In4;
                    break;

                case InputField.In5:
                    inputValue = input.In5;
                    break;

                case InputField.In6:
                    inputValue = input.In6;
                    break;

                case InputField.In7:
                    inputValue = input.In7;
                    break;

                case InputField.In8:
                    inputValue = input.In8;
                    break;

                case InputField.Inkey:
                    inputValue = input.Inkey;
                    break;

            }
        }

        private bool _isCriteriaMetOriginal()
        {
            var result = false;
            switch (conditionField)
            {
                case ConditionField.EQ:
                    result = inputValue == threshold;
                    break;
                case ConditionField.NEQ:
                    result = inputValue != threshold;
                    break;
                case ConditionField.GT:
                    result = inputValue > threshold;
                    break;
                case ConditionField.LT:
                    result = inputValue < threshold;
                    break;
                case ConditionField.GTE:
                    result = inputValue >= threshold;
                    break;
                case ConditionField.LTE:
                    result = inputValue <= threshold;
                    break;
            }
            result = result && !isRelaxTime;
            return result;
        }

        public bool IsCriteriaMet()
        {
            return _isCriteriaMetOriginal();
        }

        public bool IsCriteriaMet(bool isInverseFeedback)
        {
            return _isCriteriaMetOriginal() != isInverseFeedback;
        }

    }
}