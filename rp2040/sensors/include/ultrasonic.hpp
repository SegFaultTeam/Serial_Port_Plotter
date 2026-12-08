#pragma once
#include <array>
#include <cstdint>
#include "sensors.hpp"
#include <optional>
#include <string_view>

#include "pico/stdlib.h" // IWYU pragma: keep


struct Result
{
    bool ready;
    int16_t distance;
    explicit operator bool() const
    {
        return ready;
    }
};

class HSsensor : public ISensor
{
    private:
    enum state : uint8_t
    {
        IDLE,
        TRIG_HIGH,
        WAIT_ECHO_HIGH,
        MEASURING,
        DONE
    };
    
    static constexpr uint8_t US_PER_CM = 58;
    static constexpr uint8_t FILTER_SIZE = 7;
    static constexpr uint32_t COOLDOWN_US = 60000;
    
    state st{IDLE};
    
    uint32_t state_entry_time{};
    uint32_t echo_time{};
    
    uint8_t echo;
    uint8_t trigg;
    uint16_t horizon;
    uint32_t horizon_us;
    
    std::array<int16_t, FILTER_SIZE> history{};
    uint8_t hist_idx{0};
    
    void push(int16_t value);
    Result upd();
public:
    HSsensor(uint8_t ECHO, uint8_t TRIG, uint16_t horizon) ;
    bool init() override;
    std::string_view ToString() override;
    std::optional<uint32_t> give_Sample() override;
    [[nodiscard]]int16_t get_cm() const;  
};