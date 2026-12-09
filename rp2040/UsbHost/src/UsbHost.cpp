#include "UsbHost.hpp"
#include "pico/stdlib.h"
#include <cstdint>
#include <hardware/gpio.h>
#include <pico/error.h>
#include <pico/stdio.h>
#include <pico/stdio_usb.h>
#include <pico/time.h>
#include <utility>
UsbHost::UsbHost(std::array<std::unique_ptr<ISensor>, 3> &&Sensors_List, uint8_t led_pin)
    : Sensors_List(std::move(Sensors_List)), led_pin(led_pin) {}

uint32_t UsbHost::time_for_sampling() {
  if (Sensors_List[active_channel]->ToString() == "DHT22") {
    return 250'000;
  } else {
    return 250'000;
  }
}

void UsbHost::ListSensors(){
    stdio_printf("%lu\n", Sensors_List.size());
    for (auto &v : Sensors_List) {
        stdio_printf("%lu\n", v->ToString());
    }
}

bool UsbHost::choose_ch(char ch) {
  if (ch == TEMPERATURE_ID) {
    for (uint8_t i{}; i < Sensors_List.size(); i++) {
      if (Sensors_List[i]->ToString() == "DHT22") {
        active_channel = i;
        ch_selected = true;
        return true;
      }
    }
  } else if (ch == LIGHT_ID) {
    for (uint8_t i{}; i < Sensors_List.size(); i++) {
      if (Sensors_List[i]->ToString() == "ldr") {
        active_channel = i;
        ch_selected = true;
        return true;
      }
    }
  } else if (ch == ULTRASONIC_ID) {
    for (uint8_t i{}; i < Sensors_List.size(); i++) {
      if (Sensors_List[i]->ToString() == "HC-SR04") {
        active_channel = i;
        ch_selected = true;
        return true;
      }
    }
  }
  return false;
}

void UsbHost::run() {
  while (true) {
    switch (connected_status) {
    case UsbConnectionStates::NOT_CONNECTED:
      while (!stdio_usb_connected()) {
        tight_loop_contents();
      }
      ch_selected = false;
      connected_status = UsbConnectionStates::WAITING;
      break;
    case UsbConnectionStates::WAITING:
      while (stdio_usb_connected()) {
        int ch = stdio_getchar_timeout_us(0);
        if (ch == PICO_ERROR_TIMEOUT)
          continue;
        if (ch == START_HANDSHAKE) {
          connected_status = UsbConnectionStates::HANDSHAKE;
          break;
        }
      }
      if (!stdio_usb_connected()) {
        connected_status = UsbConnectionStates::NOT_CONNECTED;
      }
      break;
    case UsbConnectionStates::HANDSHAKE:
      if (!stdio_usb_connected()) {
        connected_status = UsbConnectionStates::NOT_CONNECTED;
        break;
      } else {
        stdio_printf("%c\n", ANSWER_HANDSHAKE);
        connected_status = UsbConnectionStates::WORK;
      }
      break;
    case UsbConnectionStates::WORK:
      if (!stdio_usb_connected()) {
        connected_status = UsbConnectionStates::NOT_CONNECTED;
        break;
      }
      int ch = stdio_getchar_timeout_us(0);
      if (ch == '\r' || ch == '\n')
        break;
      if (ch == PICO_ERROR_TIMEOUT) {
          if (!ch_selected) break;
        if (absolute_time_diff_us(saved_time_stamp, get_absolute_time()) <
            time_for_sampling()) {
          break;
        }
        saved_time_stamp = get_absolute_time();
        auto val = Sensors_List[active_channel]->give_Sample();
        if (!val)
          stdio_printf("%c\n", ERR_ID);
        else {
          uint8_t toSent = 0;
          if (Sensors_List[active_channel]->ToString() == "DHT22") {
            toSent = TEMPERATURE_ID;
          } else if (Sensors_List[active_channel]->ToString() == "ldr") {
            toSent = LIGHT_ID;
          } else if (Sensors_List[active_channel]->ToString() == "HC-SR04") {
            toSent = ULTRASONIC_ID;
          }
          stdio_printf("%c;%lu\n", toSent, val.value());
        }
      } else {
          if (ch == LED_ID) {
              gpio_xor_mask(1UL << led_pin);
          }
          else if (ch == SENSORS_ID) {
              ListSensors();
          }
          else if (!choose_ch(ch)) {
              stdio_printf("%c\n", ERR_ID);
          }
      }
      break;
    }
  }
}
