Imports Windows.Devices.Bluetooth.Advertisement

Module Program

    Sub Main()

        Dim watcher As New BluetoothLEAdvertisementWatcher()

        AddHandler watcher.Received,
            Sub(sender, args)

                Console.WriteLine(
                    $"Address: {args.BluetoothAddress:X12} | RSSI: {args.RawSignalStrengthInDBm} dBm"
                )

            End Sub

        watcher.Start()

        Console.WriteLine("Scanning...")
        Console.WriteLine("Press ENTER to stop.")

        Console.ReadLine()

        watcher.Stop()

    End Sub

End Module
