#include <cstdint>
enum class UsbConnectionStates : uint8_t{
    NOT_CONNECTED,
    WAITING,
    HANDSHAKE,
    WORK,
};

inline constexpr uint8_t START_HANDSHAKE = 0x27U;
inline constexpr uint8_t ANSWER_HANDSHAKE = 0x72U;
inline constexpr uint8_t TEMPERATURE_ID = 0x54U;
inline constexpr uint8_t LIGHT_ID = 0x4CU;
inline constexpr uint8_t LED_ID = 0x6CU;
inline constexpr uint8_t SENSORS_ID = 0x53;
inline constexpr uint8_t ULTRASONIC_ID = 0x55U;
inline constexpr uint8_t ERR_ID = 0x45U;