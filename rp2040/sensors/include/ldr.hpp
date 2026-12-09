#include "sensors.hpp"
#include "hardware/adc.h"
#include <array>
#include <cstdint>
#include <pico/types.h>
class Ldr : public ISensor{
private:
    uint16_t static constexpr dma_arr_size = 1000;
    uint8_t input{0}; 
    uint8_t pin{26};
    int dma_chan;
    std::array<uint16_t, dma_arr_size>dma_arr;
public:
    Ldr(uint8_t input, uint8_t pin);
    bool init() override;
    std::optional<uint32_t> give_Sample() override;
    std::string_view ToString() override;
};