module;

#include <SDL3/SDL.h>

#include <stdexcept>
#include <format>

export module Glimpse;
export import :Logger;

export namespace gmp
{
    class Glimpse final
    {
    public:
        Glimpse()
        {
            if (!SDL_Init(SDL_INIT_VIDEO))
                throw std::runtime_error(std::format("Failed to initialize SDL: {}", SDL_GetError()));
        }
        
        ~Glimpse()
        {
            SDL_Quit();
        }
    };
}