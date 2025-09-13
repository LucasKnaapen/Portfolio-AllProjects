import serial
import serial.tools.list_ports
import socket
import time

# --- Configuratie ---
BAUD_RATE = 9600
UNITY_IP = '127.0.0.1'
UNITY_PORT = 8888

def find_com_port():
    """Zoek automatisch naar een seriële poort van een MicroPython/Arduino board."""
    ports = serial.tools.list_ports.comports()
    for port in ports:
        if port.vid and port.pid:
            return port.device
    return None

def main():
    com_port = find_com_port()
    if not com_port:
        print("Geen MicroPython/Arduino board gevonden.")
        return

    print(f"Board gevonden op {com_port}")

    ser = serial.Serial(com_port, BAUD_RATE, timeout=1)
    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    time.sleep(2)  # Wacht tot board klaar is

    print("Start met verzenden van data naar Unity...")

    try:
        while True:
            if ser.in_waiting > 0:
                line = ser.readline().decode('utf-8').strip()
                if line:
                    # Direct doorsturen zonder afronden of veranderen
                    print(line)
                    sock.sendto(line.encode('utf-8'), (UNITY_IP, UNITY_PORT))

        

    except KeyboardInterrupt:
        print("Gestopt door gebruiker.")
    finally:
        ser.close()
        sock.close()
        print("Verbinding gesloten.")

if __name__ == "__main__":
    main()
