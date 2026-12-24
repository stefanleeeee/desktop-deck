namespace DesktopDeck;

internal static class EditorPropertyNames {
    public static string For(string name) => name switch {
        "UseMonitorPalette" => "Стандартные цвета CPU / GPU / RAM",
        "UseIndividualColors" => "Использовать индивидуальные цвета", "WidgetAccent" => "Цвет новых виджетов (#RRGGBB)",
        "Columns" => "Столбцы", "Rows" => "Строки", "Name" or "Label" => "Название",
        "Column" => "Столбец (от 0)", "Row" => "Строка (от 0)", "ColumnSpan" => "Ширина в клетках",
        "RowSpan" => "Высота в клетках", "Accent" => "Цвет (#RRGGBB)", "Type" => "Тип виджета",
        "ShowLabel" => "Показывать подпись", "ShowUsage" => "Показывать загрузку", "ShowTemperature" => "Показывать температуру",
        "ShowFrequency" => "Показывать частоту", "BuiltinIcon" => "Встроенный значок", "Application" => "Приложение",
        "ConnectionKind" => "Подключение: usb_adb / wifi / serial", "Host" => "Адрес планшета", "TcpPort" => "TCP-порт",
        "TransmitAssets" => "Передавать иконки", "ComPort" => "COM-порт", "BaudRate" => "Скорость UART",
        "AdbPath" => "Путь к adb.exe", "Serial" => "USB-номер планшета", "KeepScreenOn" => "Не гасить экран планшета",
        "AutoStart" => "Запускать вместе с Windows", "TelemetryMilliseconds" => "Обновление мониторинга, мс",
        "CpuUseUtility" => "Учитывать производительность процессора", "GameTelemetryMilliseconds" => "Обновление в игровом режиме, мс",
        "GameDisableTelemetry" => "Отключить мониторинг в игровом режиме", "GameGpuMonitoring" => "Мониторить GPU в игровом режиме",
        "GpuAdapterId" => "Идентификатор видеокарты", "GpuAdapterName" => "Название видеокарты", "EditorAccent" => "Основной цвет интерфейса (#RRGGBB)",
        _ => name
    };
}
