#include <windows.h>
#include <tlhelp32.h>
#include <string>
#include <sstream>
#include <cstdio>

using namespace std;

const wchar_t* LOG_PATH = L"C:\\Users\\Егор\\source\\repos\\UP_Adarchenko_Alsha\\ServiceFile.log"; // C:\\Users\\234824\\source\\repos\\UP_Adarchenko_Alsha\\ServiceFile.log // Для колледжа
const wchar_t* TARGET_PROCESS = L"notepad.exe";

SERVICE_STATUS g_ServiceStatus = {};
SERVICE_STATUS_HANDLE g_StatusHandle = nullptr;
HANDLE g_hStopEvent = nullptr;
volatile LONG g_nCount = 0;

void WriteLog(const wstring& message)
{
    HANDLE hFile = CreateFileW(LOG_PATH, FILE_APPEND_DATA, FILE_SHARE_READ, nullptr, OPEN_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr);

    if (hFile == INVALID_HANDLE_VALUE)
        return;

    SYSTEMTIME st;
    GetLocalTime(&st);

    wchar_t timeBuf[64];
    swprintf_s(timeBuf, L"[%04d-%02d-%02d %02d:%02d:%02d] ",
        st.wYear, st.wMonth, st.wDay,
        st.wHour, st.wMinute, st.wSecond);

    wstring line = wstring(timeBuf) + message + L"\r\n";

    int sizeNeeded = WideCharToMultiByte(CP_UTF8, 0, line.c_str(), (int)line.size(), nullptr, 0, nullptr, nullptr);
    string utf8(sizeNeeded, 0);
    WideCharToMultiByte(CP_UTF8, 0, line.c_str(), (int)line.size(), &utf8[0], sizeNeeded, nullptr, nullptr);

    DWORD written = 0;
    WriteFile(hFile, utf8.data(), (DWORD)utf8.size(), &written, nullptr);
    CloseHandle(hFile);
}

bool IsProcessRunning(const wchar_t* processName)
{
    HANDLE hSnapshot = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
    if (hSnapshot == INVALID_HANDLE_VALUE)
        return false;

    PROCESSENTRY32W pe = {};
    pe.dwSize = sizeof(pe);

    bool found = false;
    if (Process32FirstW(hSnapshot, &pe))
    {
        do
        {
            if (_wcsicmp(pe.szExeFile, processName) == 0)
            {
                found = true;
                break;
            }
        } while (Process32NextW(hSnapshot, &pe));
    }

    CloseHandle(hSnapshot);
    return found;
}

void UpdateStatus(DWORD state, DWORD waitHint = 0)
{
    g_ServiceStatus.dwCurrentState = state;
    g_ServiceStatus.dwWaitHint = waitHint;
    if (state == SERVICE_START_PENDING)
        g_ServiceStatus.dwControlsAccepted = 0;
    else
        g_ServiceStatus.dwControlsAccepted = SERVICE_ACCEPT_STOP | SERVICE_ACCEPT_SHUTDOWN;

    if (state == SERVICE_RUNNING || state == SERVICE_STOPPED)
        g_ServiceStatus.dwCheckPoint = 0;
    else
        g_ServiceStatus.dwCheckPoint++;

    SetServiceStatus(g_StatusHandle, &g_ServiceStatus);
}

void WINAPI ServiceCtrlHandler(DWORD ctrlCode)
{
    if (ctrlCode == SERVICE_CONTROL_STOP || ctrlCode == SERVICE_CONTROL_SHUTDOWN)
    {
        UpdateStatus(SERVICE_STOP_PENDING, 5000);
        if (g_hStopEvent)
            SetEvent(g_hStopEvent);
    }
}

void WINAPI ServiceMain(DWORD argc, LPWSTR* argv)
{
    g_StatusHandle = RegisterServiceCtrlHandlerW(L"DemoService", ServiceCtrlHandler);
    if (!g_StatusHandle)
    {
        WriteLog(L"Ошибка регистрации обработчика службы");
        return;
    }

    g_ServiceStatus.dwServiceType = SERVICE_WIN32_OWN_PROCESS;
    g_ServiceStatus.dwServiceSpecificExitCode = 0;
    g_ServiceStatus.dwWin32ExitCode = 0;
    g_ServiceStatus.dwCheckPoint = 0;
    g_ServiceStatus.dwWaitHint = 0;

    UpdateStatus(SERVICE_START_PENDING, 3000);

    g_hStopEvent = CreateEventW(nullptr, TRUE, FALSE, nullptr);
    if (!g_hStopEvent)
    {
        WriteLog(L"Ошибка создания события остановки");
        UpdateStatus(SERVICE_STOPPED);
        return;
    }

    WriteLog(L"Служба DemoService запущена");
    UpdateStatus(SERVICE_RUNNING);

    bool wasRunning = false;
    bool everExited = false;

    while (true)
    {
        bool currentRunning = IsProcessRunning(TARGET_PROCESS);

        if (currentRunning && !wasRunning)
        {
            if (everExited)
                WriteLog(wstring(L"Процесс ") + TARGET_PROCESS + L": перезапущено");
            else
                WriteLog(wstring(L"Процесс ") + TARGET_PROCESS + L": запущено");

            wasRunning = true;
            everExited = false;
        }
        else if (!currentRunning && wasRunning)
        {
            WriteLog(wstring(L"Процесс ") + TARGET_PROCESS + L": не запущено");
            wasRunning = false;
            everExited = true;
        }
        else if (!currentRunning && !wasRunning && !everExited)
        {
            WriteLog(wstring(L"Процесс ") + TARGET_PROCESS + L": не запущено");
        }

        LONG count = InterlockedIncrement(&g_nCount);
        wstringstream ss;
        ss << L"nCount = " << count;
        WriteLog(ss.str());

        DWORD waitResult = WaitForSingleObject(g_hStopEvent, 3000);
        if (waitResult == WAIT_OBJECT_0)
            break;
    }

    WriteLog(L"Служба DemoService остановлена");

    if (g_hStopEvent)
    {
        CloseHandle(g_hStopEvent);
        g_hStopEvent = nullptr;
    }

    UpdateStatus(SERVICE_STOPPED);
}

int wmain(int argc, wchar_t* argv[])
{
    SERVICE_TABLE_ENTRYW serviceTable[] =
    {
        { (LPWSTR)L"DemoService", (LPSERVICE_MAIN_FUNCTIONW)ServiceMain },
        { nullptr, nullptr }
    };

    if (!StartServiceCtrlDispatcherW(serviceTable))
    {
        DWORD err = GetLastError();
        if (err != ERROR_FAILED_SERVICE_CONTROLLER_CONNECT)
        {
            wstringstream ss;
            ss << L"Ошибка запуска диспетчера служб. Код ошибки: " << err;
            WriteLog(ss.str());
        }
        else
        {
            WriteLog(L"Ошибка старта диспетчера: приложение запущено не через SCM");
        }
        return 1;
    }

    return 0;
}