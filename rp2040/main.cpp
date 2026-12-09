#include <array>
#include <hardware/adc.h>
#include <hardware/gpio.h>
#include <iostream>
#include <memory>
#include <pico/stdio_usb.h>
#include <pico/time.h>
#include <utility>
#include "dht.h"
#include "pico/stdlib.h"
#include "sensors.hpp"
#include "ultrasonic.hpp"
#include "ldr.hpp"
#include "dht.hpp"
#include "UsbHost.hpp"
int main() {
    stdio_init_all();

    while (!stdio_usb_connected()) tight_loop_contents();
    std::array<std::unique_ptr<ISensor>, 3> Sensors_List = {
        std::make_unique<Ldr>(0, 26),
        std::make_unique<DhtSensor>(DHT22, 15),
        std::make_unique<HSsensor>(13, 14, 200),
    };
    for (auto &v : Sensors_List)
        v->init();
    gpio_init(1);
    gpio_set_dir(1, true);
    UsbHost app{std::move(Sensors_List), 1};
    app.run();
}
