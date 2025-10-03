using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordUnscrambler
{
    class Constants
    {
        public const string OptionsOnHowToEnterScrambledWords = "Please enter the option - F for file input or M for manual input:";
        public const string OptionsOnContinueWordUnscramble = "Do you want to continue? (Y/N): ";
        
        public const string EnterScrambledWordsFileName = "Enter full path including file name: ";
        public const string EnterScrambledWordsManually = "Enter scrabled words manually (separated by ,): ";
        public const string EnteredInvalidOption = "Invalid option. Please enter F or M.";
        
        public const string ErrorScrambledWordsCannotBeLoaded = "Error: Scrambled words cannot be loaded.";
        public const string ErrorProgramWillBeTerminated = "Program will be terminated.";
        
        public const string MatchFound = "Match found for {0}: {1}";
        public const string NoMatchFound = "No match found.";
        
        public const string Yes = "Y";
        public const string No = "N";
        public const string File = "F";
        public const string Manual = "M";

        public const string wordListFileName = "wordList.txt";
    }
}
