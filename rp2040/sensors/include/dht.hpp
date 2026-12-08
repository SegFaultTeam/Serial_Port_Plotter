#include "sensors.hpp"
#include "dht.h"
#include <cstdint>
class DhtSensor : public ISensor{
    dht_model_t DHT_MODEL{DHT22};
    uint8_t DATA_PIN{15};
    dht_t _dht;
public:
    DhtSensor(dht_model_t model, uint8_t data_pin);
    bool init() override;
    std::string_view ToString() override;
    std::optional<uint32_t> give_Sample() override;
};