#include "dht.h"
#include "dht.hpp"
#include <cstdint>
DhtSensor::DhtSensor(dht_model_t model, uint8_t data_pin) : DHT_MODEL(model), DATA_PIN(data_pin){};
bool DhtSensor::init(){
    dht_init(&_dht, DHT_MODEL, pio0, DATA_PIN, true);
    dht_start_measurement(&_dht);
    return true;
}
std::string_view DhtSensor::ToString(){
    return "DHT22";
}

std::optional<uint32_t> DhtSensor::give_Sample(){
    float temperature_c;
    dht_result_t result = dht_finish_measurement_blocking(&_dht, nullptr, &temperature_c);
    dht_start_measurement(&_dht);
    if (result != DHT_RESULT_OK) return std::nullopt;
    return static_cast<uint32_t>(static_cast<int32_t>(temperature_c));
}