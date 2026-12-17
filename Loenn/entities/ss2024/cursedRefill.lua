local helpers = require("mods").requireFromPlugin("helpers")

local consts = require("mods").requireFromPlugin("consts")
local refill = {}

refill.name = "LylyraHelper/SS2024/CursedRefill"
refill.depth = -100
refill.placements = {
    {
        name = "CursedRefill",
        data = 
			helpers.createPlacementData(2, {
            oneUse = false,
            textureLocation="objects/LylyraHelper/ss2024/cursedRefill",
            refillStamina=false
        })
    }
}
refill.ignoredFields = consts.ignoredFields

function refill.texture(room, entity)
    return "objects/LylyraHelper/ss2024/cursedRefill/idle00"
end

return refill
