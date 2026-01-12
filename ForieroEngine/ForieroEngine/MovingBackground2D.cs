using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

// Token: 0x02000011 RID: 17
public class MovingBackground2D : MonoBehaviour
{
	// Token: 0x06000101 RID: 257 RVA: 0x00006500 File Offset: 0x00004700
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114819, XrefRangeEnd = 1114834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2D.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00006544 File Offset: 0x00004744
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1114927, RefRangeEnd = 1114928, XrefRangeStart = 1114834, XrefRangeEnd = 1114927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetUpSeamlessTransfomrs()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2D.NativeMethodInfoPtr_SetUpSeamlessTransfomrs_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00006588 File Offset: 0x00004788
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 1114938, RefRangeEnd = 1114942, XrefRangeStart = 1114928, XrefRangeEnd = 1114938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Transform CreateEdgeTransformPoint(Transform parent, float left, float right, float y, float z)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref left;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2D.NativeMethodInfoPtr_CreateEdgeTransformPoint_Private_Transform_Transform_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00006644 File Offset: 0x00004844
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114942, XrefRangeEnd = 1114948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2D.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00006688 File Offset: 0x00004888
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1114980, RefRangeEnd = 1114981, XrefRangeStart = 1114948, XrefRangeEnd = 1114980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateObjectTransforms()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2D.NativeMethodInfoPtr_UpdateObjectTransforms_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x000066CC File Offset: 0x000048CC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1115032, RefRangeEnd = 1115033, XrefRangeStart = 1114981, XrefRangeEnd = 1115032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSeemlessTransforms()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2D.NativeMethodInfoPtr_UpdateSeemlessTransforms_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00006710 File Offset: 0x00004910
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1115039, RefRangeEnd = 1115040, XrefRangeStart = 1115033, XrefRangeEnd = 1115039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MovingBackground2D.EdgeTransforms GetPreviousEdge(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2D.NativeMethodInfoPtr_GetPreviousEdge_Private_EdgeTransforms_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MovingBackground2D.EdgeTransforms>(intPtr3) : null;
		}
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00006778 File Offset: 0x00004978
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1115046, RefRangeEnd = 1115047, XrefRangeStart = 1115040, XrefRangeEnd = 1115046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MovingBackground2D.EdgeTransforms GetNextEdge(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2D.NativeMethodInfoPtr_GetNextEdge_Private_EdgeTransforms_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MovingBackground2D.EdgeTransforms>(intPtr3) : null;
		}
	}

	// Token: 0x06000109 RID: 265 RVA: 0x000067E0 File Offset: 0x000049E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115047, XrefRangeEnd = 1115060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MovingBackground2D()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2D.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600010A RID: 266 RVA: 0x0000682C File Offset: 0x00004A2C
	// Note: this type is marked as 'beforefieldinit'.
	static MovingBackground2D()
	{
		Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "MovingBackground2D");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr);
		MovingBackground2D.NativeFieldInfoPtr_edges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "edges");
		MovingBackground2D.NativeFieldInfoPtr_cam = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "cam");
		MovingBackground2D.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "type");
		MovingBackground2D.NativeFieldInfoPtr_speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "speed");
		MovingBackground2D.NativeFieldInfoPtr_timeScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "timeScale");
		MovingBackground2D.NativeFieldInfoPtr_reverse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "reverse");
		MovingBackground2D.NativeFieldInfoPtr_direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "direction");
		MovingBackground2D.NativeFieldInfoPtr_x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "x");
		MovingBackground2D.NativeFieldInfoPtr_xUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "xUpdate");
		MovingBackground2D.NativeFieldInfoPtr_objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "objects");
		MovingBackground2D.NativeFieldInfoPtr_leftEdge = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "leftEdge");
		MovingBackground2D.NativeFieldInfoPtr_rightEdge = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "rightEdge");
		MovingBackground2D.NativeFieldInfoPtr_leftScreenPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "leftScreenPoint");
		MovingBackground2D.NativeFieldInfoPtr_rightScreenPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "rightScreenPoint");
		MovingBackground2D.NativeFieldInfoPtr_spriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "spriteRenderer");
		MovingBackground2D.NativeFieldInfoPtr_edgeTransfomrs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "edgeTransfomrs");
		MovingBackground2D.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, 100663412);
		MovingBackground2D.NativeMethodInfoPtr_SetUpSeamlessTransfomrs_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, 100663413);
		MovingBackground2D.NativeMethodInfoPtr_CreateEdgeTransformPoint_Private_Transform_Transform_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, 100663414);
		MovingBackground2D.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, 100663415);
		MovingBackground2D.NativeMethodInfoPtr_UpdateObjectTransforms_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, 100663416);
		MovingBackground2D.NativeMethodInfoPtr_UpdateSeemlessTransforms_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, 100663417);
		MovingBackground2D.NativeMethodInfoPtr_GetPreviousEdge_Private_EdgeTransforms_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, 100663418);
		MovingBackground2D.NativeMethodInfoPtr_GetNextEdge_Private_EdgeTransforms_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, 100663419);
		MovingBackground2D.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, 100663420);
	}

	// Token: 0x0600010B RID: 267 RVA: 0x00002C74 File Offset: 0x00000E74
	public MovingBackground2D(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000056 RID: 86
	// (get) Token: 0x0600010C RID: 268 RVA: 0x00006A50 File Offset: 0x00004C50
	// (set) Token: 0x0600010D RID: 269 RVA: 0x00006A84 File Offset: 0x00004C84
	public unsafe List<MovingBackground2D.EdgeTransforms> edges
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_edges);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MovingBackground2D.EdgeTransforms>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_edges), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x0600010E RID: 270 RVA: 0x00006AAC File Offset: 0x00004CAC
	// (set) Token: 0x0600010F RID: 271 RVA: 0x00006AE0 File Offset: 0x00004CE0
	public unsafe Camera cam
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_cam);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_cam), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000058 RID: 88
	// (get) Token: 0x06000110 RID: 272 RVA: 0x00006B08 File Offset: 0x00004D08
	// (set) Token: 0x06000111 RID: 273 RVA: 0x00006B30 File Offset: 0x00004D30
	public unsafe MovingBackground2D.TypeEnum type
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_type);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_type)) = value;
		}
	}

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x06000112 RID: 274 RVA: 0x00006B54 File Offset: 0x00004D54
	// (set) Token: 0x06000113 RID: 275 RVA: 0x00006B7C File Offset: 0x00004D7C
	public unsafe float speed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_speed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_speed)) = value;
		}
	}

	// Token: 0x1700005A RID: 90
	// (get) Token: 0x06000114 RID: 276 RVA: 0x00006BA0 File Offset: 0x00004DA0
	// (set) Token: 0x06000115 RID: 277 RVA: 0x00006BC8 File Offset: 0x00004DC8
	public unsafe float timeScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_timeScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_timeScale)) = value;
		}
	}

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x06000116 RID: 278 RVA: 0x00006BEC File Offset: 0x00004DEC
	// (set) Token: 0x06000117 RID: 279 RVA: 0x00006C14 File Offset: 0x00004E14
	public unsafe bool reverse
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_reverse);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_reverse)) = value;
		}
	}

	// Token: 0x1700005C RID: 92
	// (get) Token: 0x06000118 RID: 280 RVA: 0x00006C38 File Offset: 0x00004E38
	// (set) Token: 0x06000119 RID: 281 RVA: 0x00006C60 File Offset: 0x00004E60
	public unsafe MovingBackground2D.DirectionEnum direction
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_direction);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_direction)) = value;
		}
	}

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x0600011A RID: 282 RVA: 0x00006C84 File Offset: 0x00004E84
	// (set) Token: 0x0600011B RID: 283 RVA: 0x00006CAC File Offset: 0x00004EAC
	public unsafe float x
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_x);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_x)) = value;
		}
	}

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x0600011C RID: 284 RVA: 0x00006CD0 File Offset: 0x00004ED0
	// (set) Token: 0x0600011D RID: 285 RVA: 0x00006CF8 File Offset: 0x00004EF8
	public unsafe float xUpdate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_xUpdate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_xUpdate)) = value;
		}
	}

	// Token: 0x1700005F RID: 95
	// (get) Token: 0x0600011E RID: 286 RVA: 0x00006D1C File Offset: 0x00004F1C
	// (set) Token: 0x0600011F RID: 287 RVA: 0x00006D50 File Offset: 0x00004F50
	public unsafe Il2CppReferenceArray<SpriteRenderer> objects
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_objects);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SpriteRenderer>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_objects), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000060 RID: 96
	// (get) Token: 0x06000120 RID: 288 RVA: 0x00006D78 File Offset: 0x00004F78
	// (set) Token: 0x06000121 RID: 289 RVA: 0x00006DAC File Offset: 0x00004FAC
	public unsafe Transform leftEdge
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_leftEdge);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_leftEdge), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x06000122 RID: 290 RVA: 0x00006DD4 File Offset: 0x00004FD4
	// (set) Token: 0x06000123 RID: 291 RVA: 0x00006E08 File Offset: 0x00005008
	public unsafe Transform rightEdge
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_rightEdge);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_rightEdge), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x06000124 RID: 292 RVA: 0x00006E30 File Offset: 0x00005030
	// (set) Token: 0x06000125 RID: 293 RVA: 0x00006E58 File Offset: 0x00005058
	public unsafe Vector3 leftScreenPoint
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_leftScreenPoint);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_leftScreenPoint)) = value;
		}
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x06000126 RID: 294 RVA: 0x00006E7C File Offset: 0x0000507C
	// (set) Token: 0x06000127 RID: 295 RVA: 0x00006EA4 File Offset: 0x000050A4
	public unsafe Vector3 rightScreenPoint
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_rightScreenPoint);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_rightScreenPoint)) = value;
		}
	}

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000128 RID: 296 RVA: 0x00006EC8 File Offset: 0x000050C8
	// (set) Token: 0x06000129 RID: 297 RVA: 0x00006EFC File Offset: 0x000050FC
	public unsafe SpriteRenderer spriteRenderer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_spriteRenderer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_spriteRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000065 RID: 101
	// (get) Token: 0x0600012A RID: 298 RVA: 0x00006F24 File Offset: 0x00005124
	// (set) Token: 0x0600012B RID: 299 RVA: 0x00006F58 File Offset: 0x00005158
	public unsafe MovingBackground2D.EdgeTransforms edgeTransfomrs
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_edgeTransfomrs);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MovingBackground2D.EdgeTransforms>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.NativeFieldInfoPtr_edgeTransfomrs), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x040000C1 RID: 193
	private static readonly IntPtr NativeFieldInfoPtr_edges;

	// Token: 0x040000C2 RID: 194
	private static readonly IntPtr NativeFieldInfoPtr_cam;

	// Token: 0x040000C3 RID: 195
	private static readonly IntPtr NativeFieldInfoPtr_type;

	// Token: 0x040000C4 RID: 196
	private static readonly IntPtr NativeFieldInfoPtr_speed;

	// Token: 0x040000C5 RID: 197
	private static readonly IntPtr NativeFieldInfoPtr_timeScale;

	// Token: 0x040000C6 RID: 198
	private static readonly IntPtr NativeFieldInfoPtr_reverse;

	// Token: 0x040000C7 RID: 199
	private static readonly IntPtr NativeFieldInfoPtr_direction;

	// Token: 0x040000C8 RID: 200
	private static readonly IntPtr NativeFieldInfoPtr_x;

	// Token: 0x040000C9 RID: 201
	private static readonly IntPtr NativeFieldInfoPtr_xUpdate;

	// Token: 0x040000CA RID: 202
	private static readonly IntPtr NativeFieldInfoPtr_objects;

	// Token: 0x040000CB RID: 203
	private static readonly IntPtr NativeFieldInfoPtr_leftEdge;

	// Token: 0x040000CC RID: 204
	private static readonly IntPtr NativeFieldInfoPtr_rightEdge;

	// Token: 0x040000CD RID: 205
	private static readonly IntPtr NativeFieldInfoPtr_leftScreenPoint;

	// Token: 0x040000CE RID: 206
	private static readonly IntPtr NativeFieldInfoPtr_rightScreenPoint;

	// Token: 0x040000CF RID: 207
	private static readonly IntPtr NativeFieldInfoPtr_spriteRenderer;

	// Token: 0x040000D0 RID: 208
	private static readonly IntPtr NativeFieldInfoPtr_edgeTransfomrs;

	// Token: 0x040000D1 RID: 209
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x040000D2 RID: 210
	private static readonly IntPtr NativeMethodInfoPtr_SetUpSeamlessTransfomrs_Private_Void_0;

	// Token: 0x040000D3 RID: 211
	private static readonly IntPtr NativeMethodInfoPtr_CreateEdgeTransformPoint_Private_Transform_Transform_Single_Single_Single_Single_0;

	// Token: 0x040000D4 RID: 212
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x040000D5 RID: 213
	private static readonly IntPtr NativeMethodInfoPtr_UpdateObjectTransforms_Private_Void_0;

	// Token: 0x040000D6 RID: 214
	private static readonly IntPtr NativeMethodInfoPtr_UpdateSeemlessTransforms_Private_Void_0;

	// Token: 0x040000D7 RID: 215
	private static readonly IntPtr NativeMethodInfoPtr_GetPreviousEdge_Private_EdgeTransforms_Int32_0;

	// Token: 0x040000D8 RID: 216
	private static readonly IntPtr NativeMethodInfoPtr_GetNextEdge_Private_EdgeTransforms_Int32_0;

	// Token: 0x040000D9 RID: 217
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000012 RID: 18
	public class EdgeTransforms : global::Il2CppSystem.Object
	{
		// Token: 0x0600012C RID: 300 RVA: 0x00006F80 File Offset: 0x00005180
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EdgeTransforms()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MovingBackground2D.EdgeTransforms>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2D.EdgeTransforms.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00006FCC File Offset: 0x000051CC
		// Note: this type is marked as 'beforefieldinit'.
		static EdgeTransforms()
		{
			Il2CppClassPointerStore<MovingBackground2D.EdgeTransforms>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MovingBackground2D>.NativeClassPtr, "EdgeTransforms");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MovingBackground2D.EdgeTransforms>.NativeClassPtr);
			MovingBackground2D.EdgeTransforms.NativeFieldInfoPtr_spriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D.EdgeTransforms>.NativeClassPtr, "spriteRenderer");
			MovingBackground2D.EdgeTransforms.NativeFieldInfoPtr_left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D.EdgeTransforms>.NativeClassPtr, "left");
			MovingBackground2D.EdgeTransforms.NativeFieldInfoPtr_right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2D.EdgeTransforms>.NativeClassPtr, "right");
			MovingBackground2D.EdgeTransforms.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2D.EdgeTransforms>.NativeClassPtr, 100663421);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00004557 File Offset: 0x00002757
		public EdgeTransforms(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00007048 File Offset: 0x00005248
		// (set) Token: 0x06000130 RID: 304 RVA: 0x0000707C File Offset: 0x0000527C
		public unsafe SpriteRenderer spriteRenderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.EdgeTransforms.NativeFieldInfoPtr_spriteRenderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.EdgeTransforms.NativeFieldInfoPtr_spriteRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000131 RID: 305 RVA: 0x000070A4 File Offset: 0x000052A4
		// (set) Token: 0x06000132 RID: 306 RVA: 0x000070D8 File Offset: 0x000052D8
		public unsafe Transform left
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.EdgeTransforms.NativeFieldInfoPtr_left);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.EdgeTransforms.NativeFieldInfoPtr_left), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00007100 File Offset: 0x00005300
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00007134 File Offset: 0x00005334
		public unsafe Transform right
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.EdgeTransforms.NativeFieldInfoPtr_right);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2D.EdgeTransforms.NativeFieldInfoPtr_right), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeFieldInfoPtr_spriteRenderer;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr_left;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr_right;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x02000013 RID: 19
	public enum DirectionEnum
	{
		// Token: 0x040000DF RID: 223
		None,
		// Token: 0x040000E0 RID: 224
		Right,
		// Token: 0x040000E1 RID: 225
		Left
	}

	// Token: 0x02000014 RID: 20
	public enum TypeEnum
	{
		// Token: 0x040000E3 RID: 227
		Seamless,
		// Token: 0x040000E4 RID: 228
		Objects
	}
}
