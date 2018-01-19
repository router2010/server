using System;
using System.Text.RegularExpressions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common
{
    public static class Randomize
    {
        private static readonly Random R = new Random();
        private const string BigCharacters = "ABCDEFGHIJKLMNOLPQRSTUVWXYZ";
        private const string SmallCharacters = "abcdefghijklmnopqrstuvwyz";
        private const string SpecialCharacters = "!'^+%&/()=?_/*-<>|#${[]}\\~,.:;@";
        private const string Rakams = "0123456789";
        private static MatchEvaluator _rand;

        public static string GetRandomNumber()
        {
            const string rakamAndBigCharacters = Rakams + BigCharacters;
            _rand = m => rakamAndBigCharacters[R.Next(rakamAndBigCharacters.Length)].ToString();
            return Regex.Replace("XXXXXX", "X", _rand);
        }

        public static string GetRandomRRN()
        {
            const string rakamAndBigCharacters = Rakams ;
            _rand = m => rakamAndBigCharacters[R.Next(rakamAndBigCharacters.Length)].ToString();
            return Regex.Replace("XXXXXXXXXXXX", "X", _rand);
        }

        public static int GenerateRandomNumber(int floor)
        {
            var min = "1";
            var max = "9";
            for (var i = 0; i < floor - 1; i++)
            {
                min += "0";
                max += "9";
            }
            var random = new Random();
            return random.Next(Convert.ToInt32(min), Convert.ToInt32(max));
        }
    }
}