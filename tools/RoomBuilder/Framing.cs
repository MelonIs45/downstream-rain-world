using System;
using System.Collections.Generic;

namespace Downstream.RoomBuilder;

/// <summary>
/// Where the screens of a room go when an even spread would leave one of them with everything off to one side.
/// One list for each row, from the top, of how far across each screen starts, in pixels. No two are more than 1020 apart where anyone can cross between them,
/// and everywhere that can be reached is on one of them, by sail and updraft as well.
/// </summary>
internal static class Framing
{
    private static readonly Dictionary<string, int[][]> Rows = new(StringComparer.OrdinalIgnoreCase)
    {
        // Above and below the ring there is only the middle one.
        ["dewl_c06"] = new[] { new[] { 1000 }, new[] { -20, 1000, 2020 }, new[] { 1000 } },
    };

    /// <summary>The columns to take out of each room that was drawn 136 tiles wide, counted from the left as they are in the game.</summary>
    private static readonly Dictionary<string, (int From, int To)[]> Cuts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["dcan_a01"] = new[] { (5, 10), (23, 25), (120, 127) },
        ["dcan_a03"] = new[] { (71, 82), (125, 129) },
        ["dcan_a05"] = new[] { (16, 22), (79, 84), (100, 103) },
        ["dcan_b01"] = new[] { (108, 124) },
        ["dcan_b02"] = new[] { (4, 9), (114, 119), (123, 127) },
        ["dcan_c02"] = new[] { (14, 17), (61, 66), (99, 105) },
        ["dcan_d02"] = new[] { (12, 16), (35, 41), (115, 119) },
        ["dcan_d03"] = new[] { (8, 12), (47, 51), (90, 96) },
        ["dcan_e02"] = new[] { (27, 33), (122, 131) },
        ["dcan_x01"] = new[] { (25, 30), (110, 120) },
        ["dewl_a01"] = new[] { (58, 70), (120, 123) },
        ["dewl_a03"] = new[] { (20, 33), (87, 89) },
        ["dewl_b01"] = new[] { (10, 13), (31, 37), (70, 75) },
        ["dewl_c01"] = new[] { (24, 28), (105, 116) },
        ["dewl_c03"] = new[] { (5, 21) },
        ["dewl_c05"] = new[] { (16, 21), (86, 91), (98, 102) },
        ["dewl_d01"] = new[] { (101, 117) },
        ["dewl_d03"] = new[] { (51, 55), (77, 88) },
        ["dewl_d04"] = new[] { (118, 134) },
        ["dewl_e02"] = new[] { (90, 94), (103, 108), (117, 122) },
        ["dgut_a02"] = new[] { (71, 81), (125, 130) },
        ["dgut_a05"] = new[] { (42, 50), (108, 115) },
        ["dgut_a09"] = new[] { (5, 11), (120, 129) },
        ["dgut_b02"] = new[] { (5, 21) },
        ["dgut_d02"] = new[] { (12, 28) },
        ["dgut_d03"] = new[] { (110, 126) },
        ["dgut_d04"] = new[] { (5, 13), (118, 125) },
        ["dgut_e02"] = new[] { (57, 62), (65, 75) },
        ["dgut_e07"] = new[] { (15, 19), (29, 35), (125, 129) },
        ["dgut_f02"] = new[] { (5, 10), (15, 19), (105, 110) },
        ["dgut_f03"] = new[] { (38, 45), (73, 75), (100, 105) },
        ["dgut_f04"] = new[] { (6, 13), (67, 72), (107, 109) },
        ["dgut_g01"] = new[] { (50, 55), (75, 85) },
        ["dgut_g02"] = new[] { (5, 7), (30, 43) },
        ["dmid_a01"] = new[] { (5, 11), (85, 94) },
        ["dmid_a04"] = new[] { (40, 43), (61, 66), (90, 96) },
        ["dmid_a06"] = new[] { (5, 9), (65, 76) },
        ["dmid_a06east"] = new[] { (5, 9), (65, 76) },
        ["dmid_c03"] = new[] { (10, 14), (56, 67) },
        ["dmid_e01"] = new[] { (6, 12), (119, 128) },
        ["dmid_e03"] = new[] { (5, 10), (66, 72), (116, 119) },
        ["dmid_e04"] = new[] { (5, 15), (122, 127) },
        ["dmid_e05"] = new[] { (5, 17), (120, 123) },
        ["dmid_e06"] = new[] { (40, 46), (67, 72), (127, 130) },
        ["dmid_f03"] = new[] { (24, 37), (53, 55) },
        ["dmid_f04"] = new[] { (30, 42), (127, 130) },
        ["dmid_f05"] = new[] { (5, 10), (64, 68), (125, 130) },
        ["dmid_g02"] = new[] { (4, 12), (22, 23), (39, 42), (46, 47) },
        ["dmid_g03"] = new[] { (23, 30), (83, 91) },
        ["dmid_g06"] = new[] { (7, 12), (16, 19), (107, 113) },
        ["dmid_g07"] = new[] { (69, 78), (124, 130) },
        ["dmid_h02"] = new[] { (59, 72), (90, 92) },
        ["dmid_h02east"] = new[] { (59, 72), (90, 92) },
        ["dmid_h03"] = new[] { (5, 17), (127, 130) },
        ["dmid_h06"] = new[] { (5, 17), (118, 121) },
        ["dmid_h07"] = new[] { (108, 124) },
        ["dmid_h07east"] = new[] { (108, 124) },
        ["drot_a02"] = new[] { (15, 17), (108, 115), (122, 127) },
        ["drot_b01"] = new[] { (6, 10), (57, 62), (123, 128) },
        ["drot_d02"] = new[] { (73, 80), (85, 87), (123, 128) },
        ["drot_f03"] = new[] { (4, 5), (49, 50), (85, 92), (98, 99), (128, 130) },
        ["drot_g03"] = new[] { (53, 57), (67, 72), (93, 98) },
        ["drot_h03"] = new[] { (5, 11), (69, 72), (120, 125) },
        ["dslu_a02"] = new[] { (40, 46), (84, 93) },
        ["dslu_a03"] = new[] { (5, 9), (38, 49) },
        ["dslu_b01"] = new[] { (6, 8), (59, 63), (84, 87), (91, 95) },
        ["dslu_c01"] = new[] { (33, 39), (59, 62), (125, 130) },
        ["dslu_e01"] = new[] { (15, 20), (39, 43), (125, 130) },
        ["dslu_e03"] = new[] { (8, 13), (120, 130) },
        ["dslu_f02"] = new[] { (30, 34), (53, 57), (81, 87) },
        ["dslu_f07"] = new[] { (25, 26), (63, 64), (83, 85), (108, 111), (125, 130) },
        ["dslu_g02"] = new[] { (45, 49), (59, 60), (75, 79), (103, 107) },
        ["dslu_g04"] = new[] { (73, 75), (87, 89), (95, 97), (101, 104), (126, 129) },
        ["dslu_g05"] = new[] { (42, 45), (85, 97) },
        ["dslu_g08"] = new[] { (67, 74), (106, 108), (125, 130) },
        ["dslu_h01"] = new[] { (5, 11), (25, 34) },
        ["dslu_h05"] = new[] { (65, 76), (125, 129) },
        ["dspr_e01"] = new[] { (5, 15), (126, 131) },
        ["dspr_e04"] = new[] { (5, 13), (107, 108), (115, 117), (128, 130) },
        ["dspr_e06"] = new[] { (6, 13), (115, 118), (121, 125) },
        ["dspr_e07"] = new[] { (17, 23), (35, 40), (75, 78) },
        ["dspr_t01"] = new[] { (108, 124) },
        ["dspr_t02"] = new[] { (36, 41), (114, 117), (120, 126) },
        ["dspr_w01"] = new[] { (4, 12), (122, 129) },
        ["dspr_w04"] = new[] { (4, 9), (117, 121), (125, 130) },
        ["dspr_w07"] = new[] { (59, 70), (118, 122) },
        ["dwwl_a02"] = new[] { (27, 30), (87, 93), (125, 130) },
        ["dwwl_a04"] = new[] { (22, 31), (123, 129) },
        ["dwwl_c01"] = new[] { (4, 8), (93, 98), (102, 107) },
        ["dwwl_c03"] = new[] { (69, 74), (87, 94), (129, 131) },
        ["dwwl_c04"] = new[] { (6, 8), (111, 124) },
        ["dwwl_c05"] = new[] { (63, 65), (99, 112) },
        ["dwwl_c06"] = new[] { (57, 62), (116, 126) },
        ["dwwl_d01"] = new[] { (6, 15), (110, 116) },
        ["dwwl_d03"] = new[] { (4, 10), (16, 19), (125, 130) },
        ["dwwl_d04"] = new[] { (5, 12), (48, 56) },
        ["dwwl_d05"] = new[] { (7, 12), (17, 20), (125, 131) },
        ["dwwl_e02"] = new[] { (6, 10), (43, 54) },
    };

    public static (int From, int To)[]? CutsIn(string room) => Cuts.TryGetValue(room, out (int From, int To)[] cuts) ? cuts : null;

    public static int[][]? Of(string room) => Rows.TryGetValue(Slice.Before(room), out int[][] rows) ? rows : null;
}
