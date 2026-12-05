namespace WRead {
    // The interface language. Chinese is the default; English is chosen with the language button.
    public static class Lang {
        public static bool English;
        public static string L(string zh, string en) { return English ? en : zh; }
    }
}