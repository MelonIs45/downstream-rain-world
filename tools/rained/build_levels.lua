-- Turns the room data that RoomBuilder writes into Rained levels.
-- Run by build_rooms.sh, which passes in: from (the data folder), to (the folder for levels), rooms (names, separated by commas).
local from, to = rained.scriptParams["from"], rained.scriptParams["to"]

local function rows(text)
    local result = {}
    for line in text:gmatch("[^\n]+") do result[#result + 1] = line end
    return result
end

-- Rained's own placeTile only works while its window is open, so this fills in the cells one by one.
-- fit is "force" to leave the shapes alone, "coil" to do that and fill cut-off corners, or "geometry" to change them to what the tile needs.
local function place(room, name, middleX, middleY, layer, fit)
    local tile = rained.tiles.getTileInfo(name)
    local left, top = middleX - tile.centerX, middleY - tile.centerY
    for depth, specs in ipairs({ tile.specs, tile.specs2 or {} }) do
        local at = layer + depth - 1
        if at <= 3 then
            for i, shape in ipairs(specs) do
                -- Shapes run down each column in turn. -1 means the tile doesn't use that cell.
                local x, y = left + (i - 1) // tile.height, top + (i - 1) % tile.height
                if shape >= 0 and x >= 0 and y >= 0 and x < room.width and y < room.height then
                    if fit == "geometry" then rained.cells.setGeo(x, y, at, shape) end
                    -- A corner the tile leaves open, in solid ground, keeps the ground's own material, or it shows as a hole.
                    local filled = fit == "coil" and shape >= 2 and shape <= 5 and rained.cells.getGeo(x, y, at) == 1
                    if not filled and (x ~= middleX or y ~= middleY or depth > 1) then rained.cells.setTileRoot(x, y, at, middleX, middleY, layer) end
                end
            end
        end
    end
    rained.cells.setTileHead(middleX, middleY, layer, name)
end

for name in rained.scriptParams["rooms"]:gmatch("[^,]+") do
    local room = dofile(from .. "/" .. name .. ".lua")
    rained.newLevel(room.width, room.height)
    local level = rained.level
    level.borderLeft, level.borderTop, level.borderRight, level.borderBottom = table.unpack(room.border)
    level.tileSeed = room.seed
    level.hasSunlight = true

    for layer = 1, 3 do
        local shapes, materials = rows(room[layer].geometry), rows(room[layer].material)
        for y = 0, room.height - 1 do
            for x = 0, room.width - 1 do
                rained.cells.setGeo(x, y, layer, tonumber(shapes[y + 1]:sub(x + 1, x + 1)))
                local material = materials[y + 1]:byte(x + 1) - 96
                if material > 0 then rained.cells.setMaterial(x, y, layer, room.materials[material]) end
            end
        end
    end
    for _, object in ipairs(room.objects) do rained.cells.addObject(object[1], object[2], 1, object[3]) end

    for _, tile in ipairs(room.tiles) do place(room, table.unpack(tile)) end

    for i = rained.cameras.getCount(), 1, -1 do rained.cameras.removeCamera(i) end
    for _, spot in ipairs(room.cameras) do rained.cameras.addCamera(rained.cameras.newCamera(spot[1], spot[2])) end

    for _, wanted in ipairs(room.effects) do
        local effect = rained.effects.newEffect(wanted.name)
        if wanted.layers ~= "" then effect:setOption("Layers", wanted.layers) end
        if wanted.colour then effect:setOption("Color", wanted.colour) end
        local strength = rows(wanted.strength)
        for y = 0, room.height - 1 do
            for x = 0, room.width - 1 do
                effect:setMatrixValue(x, y, tonumber(strength[y + 1]:sub(x + 1, x + 1)) * 100 / 9)
            end
        end
        rained.effects.addEffect(effect)
    end

    rained.level.save(to .. "/" .. name .. ".txt", { noOpen = true, noHistory = true })
    print("built " .. name)
end
