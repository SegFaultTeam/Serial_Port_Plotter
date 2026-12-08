cmake_minimum_required(VERSION 3.13)

# Project name:
set(PROJECT rp2040)

# You do not need to modify the rest of this file!

if (NOT DEFINED ENV{PICO_SDK_PATH})
    message("PICO_SDK_PATH not set, looking for alternative paths")
    if (EXISTS $ENV{HOME}/Pico/pico-sdk)
        set(PICO_SDK_PATH $ENV{HOME}/Pico/pico-sdk)
    elseif(EXISTS $ENV{HOME}/pico/pico-sdk)
        set(PICO_SDK_PATH $ENV{HOME}/pico/pico-sdk)
    elseif (EXISTS $ENV{HOME}/pico-sdk)
        set(PICO_SDK_PATH $ENV{HOME}/pico-sdk)
    else()
        message(FATAL_ERROR "PICO_SDK_PATH not set and SDK not found in default locations")
    endif()
    message("PICO_SDK_PATH set to ${PICO_SDK_PATH}")
else()
    set(PICO_SDK_PATH $ENV{PICO_SDK_PATH})
    message("PICO_SDK_PATH found in ENV and set to ${PICO_SDK_PATH}")
endif()

set(PICO_BOARD "pico")
set(ENABLE_WIFI off)
set(CMAKE_EXPORT_COMPILE_COMMANDS ON)
set(PICO_SDK_FETCH_FROM_GIT off)
include(pico_sdk_import.cmake)

project(${PROJECT})

pico_sdk_init()

add_compile_options(-Wall -Wno-format -Wno-unused-function -Wno-maybe-uninitialized)

file(GLOB SOURCES CONFIGURE_DEPENDS "*.h" "*.c" "*.cpp" "*.hpp" "sensors/src/*.cpp" "UsbHost/src/*.cpp")
add_executable(${PROJECT} ${SOURCES})
target_include_directories(${PROJECT} PRIVATE sensors/include UsbHost/include)

add_subdirectory(ext/pico_dht/dht)
target_link_libraries(${PROJECT} pico_stdlib hardware_adc hardware_dma dht pico_float)

pico_add_extra_outputs(${PROJECT})

pico_enable_stdio_usb(${PROJECT} 1)
pico_enable_stdio_uart(${PROJECT} 0)

if (${ENABLE_WIFI} AND PICO_CYW43_SUPPORTED)
    add_compile_definitions(WIFI)
    target_link_libraries(${PROJECT_NAME} pico_cyw43_arch_none)
endif ()

# Flash with picotool: `cmake --preset e && cd build && ninja load`
find_program(PICOTOOL_EXECUTABLE picotool)

if (PICOTOOL_EXECUTABLE)
    add_custom_target(load
        COMMAND ${PICOTOOL_EXECUTABLE} load -f -x $<TARGET_FILE_DIR:${PROJECT}>/${PROJECT}.uf2
        DEPENDS ${PROJECT}
        COMMENT "Loading ${PROJECT}.uf2 to Pico"
        USES_TERMINAL
        VERBATIM
    )
else ()
    message(WARNING "picotool was not found: target 'load' will not be available")
endif ()