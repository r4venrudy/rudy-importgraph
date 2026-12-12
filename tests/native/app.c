__declspec(dllimport) int Add(int value);
__declspec(dllexport) int Run(int value) { return Add(value); }
int DllMain(void *module, unsigned long reason, void *reserved) { return 1; }
