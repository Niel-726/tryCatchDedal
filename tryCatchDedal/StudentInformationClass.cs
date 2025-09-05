using System;

namespace tryCatchDedal
{
    
    internal static class StudentInformationClass
    {
        public static long SetStudentNo = 0;
        public static string SetFullName = string.Empty;
        public static string SetProgram = string.Empty;
        public static int SetAge = 0;
        public static string SetBirthday = string.Empty; 
        public static string SetGender = string.Empty;
        public static string SetContactNo = string.Empty;

        public static void Clear()
        {
            SetStudentNo = 0;
            SetFullName = string.Empty;
            SetProgram = string.Empty;
            SetAge = 0;
            SetBirthday = string.Empty;
            SetGender = string.Empty;
            SetContactNo = string.Empty;
        }
    }
}
