#include "ultrasonic.hpp"

#include <cstdint>
#include "algorithm"
#include <hardware/gpio.h>
#include <hardware/timer.h>
#include <optional>
#include <pico/time.h>

HSsensor::HSsensor(uint8_t ECHO, uint8_t TRIG, uint16_t horizon) : echo(ECHO), trigg(TRIG), horizon(horizon), horizon_us(horizon * US_PER_CM) 
{
}

Result HSsensor::upd()
{
    Result res{.ready = false, .distance = 0};
    uint32_t now = time_us_32();

    switch (st)
    {
    case IDLE:
        gpio_put(trigg, 1);
        state_entry_time = now;
        st = TRIG_HIGH;
        break;

    case TRIG_HIGH:
        if (now - state_entry_time >= 10)
        {
            gpio_put(trigg, 0);
            state_entry_time = now;
            st = WAIT_ECHO_HIGH;
        }
        break;

    case WAIT_ECHO_HIGH:
        if (gpio_get(echo))
        {
            echo_time = now;
            st = MEASURING;
            break;
        }
        if (now - state_entry_time >= horizon_us)
        {
            push(horizon);
            res = {true, get_cm()};
            state_entry_time = now;
            st = DONE;
        }
        break;

    case MEASURING:
        if (gpio_get(echo) == 0)
        {
            int16_t raw = (now - echo_time) / US_PER_CM;

            if (raw >= 2 && raw <= horizon)
                push(raw);
            else
                push(horizon);

            res = {true, get_cm()};
            state_entry_time = now;
            st = DONE;
            break;
        }
        if (now - echo_time >= horizon_us)
        {
            push(horizon);
            res = {true, get_cm()};
            state_entry_time = now;
            st = DONE;
        }
        break;

    case DONE:
        if (now - state_entry_time > COOLDOWN_US)
        {
            st = IDLE;
        }
        break;
    }
    return res;
}



[[nodiscard]]int16_t HSsensor::get_cm() const 
{
    auto sorted_history = history; 
    std::nth_element(sorted_history.begin(), sorted_history.begin() + (FILTER_SIZE / 2), sorted_history.end());
    return sorted_history[FILTER_SIZE / 2];
}
void HSsensor::push(int16_t value)
{
    history[hist_idx] = value;
    hist_idx = (hist_idx + 1) % FILTER_SIZE;
}



bool HSsensor::init() {
    gpio_init(trigg);
    gpio_init(echo);
    gpio_set_dir(trigg, GPIO_OUT);
    gpio_set_dir(echo, GPIO_IN);
    gpio_put(trigg, 0);
    for (auto &v : history)
        v = static_cast<int16_t>(horizon);
    return true;
}

std::string_view HSsensor::ToString(){
    return "HC-SR04";
}

std::optional<uint32_t> HSsensor::give_Sample(){
    auto time_now = get_absolute_time();
    while (absolute_time_diff_us(time_now, get_absolute_time()) < 1'000'000) {
        auto val_now = upd();
        if (val_now.ready) {
            return get_cm();
        }
    }
    return std::nullopt;
}
