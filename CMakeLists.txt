cmake_minimum_required(VERSION 4.0)
project(Glimpse)

set(CMAKE_CXX_STANDARD 20)

file(GLOB_RECURSE GLIMPSE_SRC CONFIGURE_DEPENDS src/*.h src/*.cpp)
file(GLOB_RECURSE GLIMPSE_MODULES CONFIGURE_DEPENDS src/*.cppm)

add_executable(Glimpse ${GLIMPSE_SRC})
target_sources(Glimpse PRIVATE FILE_SET CXX_MODULES FILES ${GLIMPSE_MODULES})

add_subdirectory(lib)
target_link_libraries(Glimpse PRIVATE SDL3::SDL3)