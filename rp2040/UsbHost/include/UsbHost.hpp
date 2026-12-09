#include "sensors.hpp"
#include <array>
#include <cstdint>
#include <memory>
#include <pico/types.h>
#include "UsbHostConf.hpp"
class UsbHost{
    static constexpr uint32_t time_for_sampling = 250'000;
    std::array<std::unique_ptr<ISensor>, 3> Sensors_List;
    UsbConnectionStates connected_status = UsbConnectionStates::NOT_CONNECTED;
    uint8_t active_channel{0};
    bool ch_selected{};
    absolute_time_t saved_time_stamp{};
    uint8_t led_pin;
    
    bool choose_ch(char ch);
    void ListSensors();
public:
    UsbHost(std::array<std::unique_ptr<ISensor>, 3> &&Sensors_List, uint8_t led_pin);
    void run();  
};