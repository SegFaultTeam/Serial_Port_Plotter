#pragma once
#include <cstdint>
#include <optional>
#include <string_view>
class ISensor{
    public:
        virtual bool init() = 0;
        virtual std::optional<uint32_t> give_Sample() = 0;
        virtual std::string_view ToString() = 0;
        virtual ~ISensor() = default;
        ISensor(const ISensor&) = delete;
        ISensor& operator=(const ISensor&) = delete;
    protected:
        ISensor() = default;
};