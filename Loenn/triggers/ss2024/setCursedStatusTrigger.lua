local helpers = require("mods").requireFromPlugin("helpers")

local consts = require("mods").requireFromPlugin("consts")

local cursedStatusTrigger = {}
cursedStatusTrigger.name = "LylyraHelper/SSC2024/SetCursedStatusTrigger"
cursedStatusTrigger.placements = {
    name = "main",
    data =
    helpers.createPlacementData(1, {
        curse=false,
        oneTime=false
    })
}
cursedStatusTrigger.ignoredFields = consts.ignoredFields


return cursedStatusTrigger
