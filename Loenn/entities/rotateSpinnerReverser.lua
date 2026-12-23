local helpers = require("mods").requireFromPlugin("helpers")
local consts = require("mods").requireFromPlugin("consts")

local controller = {}

controller.name = "LylyraHelper/RotateSpinnerReverser"
controller.depth = -100
controller.ignoredFields = consts.ignoredFields

local triggerModes = {"On Dash", "Match Flag"}

controller.fieldInformation = {
    mode = {
        options = triggerModes,
        editable = false
    }
}
controller.placements = {
    {
        name = "main",
        data =
        helpers.createPlacementData(1, {
            flag = "",
            pauseFlag = "",
            forceOffFlag = "",
            mode = "On Dash"
        })
    }
}

function controller.texture(room, entity)
    return "objects/LylyraHelper/rotateSpinnerReverser/icon"
end

return controller
