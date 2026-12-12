__declspec(dllexport) int Add(int value) { return value + 1; }
int DllMain(void *module, unsigned long reason, void *reserved) { return 1; }
