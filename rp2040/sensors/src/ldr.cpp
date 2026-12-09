#include "ldr.hpp"
#include <algorithm>
#include <cstdint>
#include <hardware/adc.h>
#include "hardware/dma.h"

Ldr::Ldr(uint8_t channel, uint8_t pin) : input(channel), pin(pin){}
bool Ldr::init(){
    adc_init();
    adc_gpio_init(pin);
    adc_select_input(input);
    adc_fifo_setup(true, true, 1, false, false);
    adc_set_clkdiv(0);   
    dma_chan = dma_claim_unused_channel(true);
    dma_channel_config c = dma_channel_get_default_config(dma_chan);
    channel_config_set_transfer_data_size(&c, DMA_SIZE_16);
    channel_config_set_read_increment(&c, false);
    channel_config_set_write_increment(&c, true);
    channel_config_set_dreq(&c, DREQ_ADC);
    dma_channel_configure(dma_chan, &c, dma_arr.data(), &adc_hw->fifo, dma_arr_size, true);
    adc_run(true);
    return true;
}

std::string_view Ldr::ToString(){
    return "ldr";
}

std::optional<uint32_t> Ldr::give_Sample(){
    if (!dma_channel_is_busy(dma_chan)){
        adc_run(false);
        adc_fifo_drain();
        dma_channel_set_write_addr(dma_chan, dma_arr.data(), true); 
        adc_run(true);
    }
    auto sorted_history = dma_arr; 
    std::nth_element(sorted_history.begin(), sorted_history.begin() + (dma_arr_size / 2), sorted_history.end());
    return sorted_history[dma_arr_size / 2];
}
