using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x0200000E RID: 14
public class DesignResolution : MonoBehaviour
{
	// Token: 0x17000054 RID: 84
	// (get) Token: 0x060000E2 RID: 226 RVA: 0x00005E64 File Offset: 0x00004064
	public unsafe static Vector2 scaler
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114743, XrefRangeEnd = 1114765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignResolution.NativeMethodInfoPtr_get_scaler_Public_Static_get_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00005EA8 File Offset: 0x000040A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114765, XrefRangeEnd = 1114771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignResolution.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00005EEC File Offset: 0x000040EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114771, XrefRangeEnd = 1114777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignResolution.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00005F30 File Offset: 0x00004130
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114777, XrefRangeEnd = 1114794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignResolution.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00005F74 File Offset: 0x00004174
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114794, XrefRangeEnd = 1114798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector2 AspectRatio(int width, int height)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref width;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignResolution.NativeMethodInfoPtr_AspectRatio_Public_Static_Vector2_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00005FDC File Offset: 0x000041DC
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe DesignResolution()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignResolution.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00006028 File Offset: 0x00004228
	// Note: this type is marked as 'beforefieldinit'.
	static DesignResolution()
	{
		Il2CppClassPointerStore<DesignResolution>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "DesignResolution");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr);
		DesignResolution.NativeFieldInfoPtr__scaler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr, "_scaler");
		DesignResolution.NativeFieldInfoPtr__width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr, "_width");
		DesignResolution.NativeFieldInfoPtr__height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr, "_height");
		DesignResolution.NativeFieldInfoPtr_designResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr, "designResolution");
		DesignResolution.NativeFieldInfoPtr_currentResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr, "currentResolution");
		DesignResolution.NativeFieldInfoPtr_OnDisplayResolutionChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr, "OnDisplayResolutionChange");
		DesignResolution.NativeMethodInfoPtr_get_scaler_Public_Static_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr, 100663400);
		DesignResolution.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr, 100663401);
		DesignResolution.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr, 100663402);
		DesignResolution.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr, 100663403);
		DesignResolution.NativeMethodInfoPtr_AspectRatio_Public_Static_Vector2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr, 100663404);
		DesignResolution.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignResolution>.NativeClassPtr, 100663405);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00002C74 File Offset: 0x00000E74
	public DesignResolution(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x060000EA RID: 234 RVA: 0x00006148 File Offset: 0x00004348
	// (set) Token: 0x060000EB RID: 235 RVA: 0x00006166 File Offset: 0x00004366
	public unsafe static Vector2 _scaler
	{
		get
		{
			Vector2 vector;
			IL2CPP.il2cpp_field_static_get_value(DesignResolution.NativeFieldInfoPtr__scaler, (void*)(&vector));
			return vector;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(DesignResolution.NativeFieldInfoPtr__scaler, (void*)(&value));
		}
	}

	// Token: 0x1700004F RID: 79
	// (get) Token: 0x060000EC RID: 236 RVA: 0x00006178 File Offset: 0x00004378
	// (set) Token: 0x060000ED RID: 237 RVA: 0x00006196 File Offset: 0x00004396
	public unsafe static float _width
	{
		get
		{
			float num;
			IL2CPP.il2cpp_field_static_get_value(DesignResolution.NativeFieldInfoPtr__width, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(DesignResolution.NativeFieldInfoPtr__width, (void*)(&value));
		}
	}

	// Token: 0x17000050 RID: 80
	// (get) Token: 0x060000EE RID: 238 RVA: 0x000061A8 File Offset: 0x000043A8
	// (set) Token: 0x060000EF RID: 239 RVA: 0x000061C6 File Offset: 0x000043C6
	public unsafe static float _height
	{
		get
		{
			float num;
			IL2CPP.il2cpp_field_static_get_value(DesignResolution.NativeFieldInfoPtr__height, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(DesignResolution.NativeFieldInfoPtr__height, (void*)(&value));
		}
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x060000F0 RID: 240 RVA: 0x000061D8 File Offset: 0x000043D8
	// (set) Token: 0x060000F1 RID: 241 RVA: 0x000061F6 File Offset: 0x000043F6
	public unsafe static Vector2 designResolution
	{
		get
		{
			Vector2 vector;
			IL2CPP.il2cpp_field_static_get_value(DesignResolution.NativeFieldInfoPtr_designResolution, (void*)(&vector));
			return vector;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(DesignResolution.NativeFieldInfoPtr_designResolution, (void*)(&value));
		}
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x060000F2 RID: 242 RVA: 0x00006208 File Offset: 0x00004408
	// (set) Token: 0x060000F3 RID: 243 RVA: 0x00006226 File Offset: 0x00004426
	public unsafe static Vector2 currentResolution
	{
		get
		{
			Vector2 vector;
			IL2CPP.il2cpp_field_static_get_value(DesignResolution.NativeFieldInfoPtr_currentResolution, (void*)(&vector));
			return vector;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(DesignResolution.NativeFieldInfoPtr_currentResolution, (void*)(&value));
		}
	}

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060000F4 RID: 244 RVA: 0x00006238 File Offset: 0x00004438
	// (set) Token: 0x060000F5 RID: 245 RVA: 0x00006263 File Offset: 0x00004463
	public unsafe static Action OnDisplayResolutionChange
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(DesignResolution.NativeFieldInfoPtr_OnDisplayResolutionChange, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(DesignResolution.NativeFieldInfoPtr_OnDisplayResolutionChange, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x040000AF RID: 175
	private static readonly IntPtr NativeFieldInfoPtr__scaler;

	// Token: 0x040000B0 RID: 176
	private static readonly IntPtr NativeFieldInfoPtr__width;

	// Token: 0x040000B1 RID: 177
	private static readonly IntPtr NativeFieldInfoPtr__height;

	// Token: 0x040000B2 RID: 178
	private static readonly IntPtr NativeFieldInfoPtr_designResolution;

	// Token: 0x040000B3 RID: 179
	private static readonly IntPtr NativeFieldInfoPtr_currentResolution;

	// Token: 0x040000B4 RID: 180
	private static readonly IntPtr NativeFieldInfoPtr_OnDisplayResolutionChange;

	// Token: 0x040000B5 RID: 181
	private static readonly IntPtr NativeMethodInfoPtr_get_scaler_Public_Static_get_Vector2_0;

	// Token: 0x040000B6 RID: 182
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x040000B7 RID: 183
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x040000B8 RID: 184
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x040000B9 RID: 185
	private static readonly IntPtr NativeMethodInfoPtr_AspectRatio_Public_Static_Vector2_Int32_Int32_0;

	// Token: 0x040000BA RID: 186
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
