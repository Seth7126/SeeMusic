using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000046 RID: 70
	public class Codec : Object
	{
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x0001C374 File Offset: 0x0001A574
		public unsafe CodecType CodecType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Codec.NativeMethodInfoPtr_get_CodecType_Public_get_CodecType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0001C3C4 File Offset: 0x0001A5C4
		public unsafe virtual int Index
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Codec.NativeMethodInfoPtr_get_Index_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001C414 File Offset: 0x0001A614
		public unsafe virtual string Name
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Codec.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0001C460 File Offset: 0x0001A660
		public unsafe virtual MediaApi MediaApi
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Codec.NativeMethodInfoPtr_get_MediaApi_Public_Virtual_Final_New_get_MediaApi_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x0001C4B0 File Offset: 0x0001A6B0
		public unsafe bool HasConfigwindow
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Codec.NativeMethodInfoPtr_get_HasConfigwindow_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0001C500 File Offset: 0x0001A700
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1053565, RefRangeEnd = 1053567, XrefRangeStart = 1053560, XrefRangeEnd = 1053565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShowConfigWindow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Codec.NativeMethodInfoPtr_ShowConfigWindow_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0001C544 File Offset: 0x0001A744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053567, XrefRangeEnd = 1053569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Codec(CodecType codecType, int index, string name, MediaApi api, bool hasConfigWindow = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Codec>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codecType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref api;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasConfigWindow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Codec.NativeMethodInfoPtr__ctor_Internal_Void_CodecType_Int32_String_MediaApi_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0001C5F4 File Offset: 0x0001A7F4
		// Note: this type is marked as 'beforefieldinit'.
		static Codec()
		{
			Il2CppClassPointerStore<Codec>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "Codec");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Codec>.NativeClassPtr);
			Codec.NativeFieldInfoPtr__codecType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Codec>.NativeClassPtr, "_codecType");
			Codec.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Codec>.NativeClassPtr, "_index");
			Codec.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Codec>.NativeClassPtr, "_name");
			Codec.NativeFieldInfoPtr__hasConfigWindow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Codec>.NativeClassPtr, "_hasConfigWindow");
			Codec.NativeFieldInfoPtr__api = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Codec>.NativeClassPtr, "_api");
			Codec.NativeMethodInfoPtr_get_CodecType_Public_get_CodecType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Codec>.NativeClassPtr, 100663940);
			Codec.NativeMethodInfoPtr_get_Index_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Codec>.NativeClassPtr, 100663941);
			Codec.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Codec>.NativeClassPtr, 100663942);
			Codec.NativeMethodInfoPtr_get_MediaApi_Public_Virtual_Final_New_get_MediaApi_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Codec>.NativeClassPtr, 100663943);
			Codec.NativeMethodInfoPtr_get_HasConfigwindow_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Codec>.NativeClassPtr, 100663944);
			Codec.NativeMethodInfoPtr_ShowConfigWindow_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Codec>.NativeClassPtr, 100663945);
			Codec.NativeMethodInfoPtr__ctor_Internal_Void_CodecType_Int32_String_MediaApi_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Codec>.NativeClassPtr, 100663946);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0000714F File Offset: 0x0000534F
		public Codec(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0001C714 File Offset: 0x0001A914
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x0001C73C File Offset: 0x0001A93C
		public unsafe CodecType _codecType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Codec.NativeFieldInfoPtr__codecType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Codec.NativeFieldInfoPtr__codecType)) = value;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0001C760 File Offset: 0x0001A960
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x0001C788 File Offset: 0x0001A988
		public unsafe int _index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Codec.NativeFieldInfoPtr__index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Codec.NativeFieldInfoPtr__index)) = value;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0001C7AC File Offset: 0x0001A9AC
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x0001C7D5 File Offset: 0x0001A9D5
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Codec.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Codec.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x0001C7FC File Offset: 0x0001A9FC
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x0001C824 File Offset: 0x0001AA24
		public unsafe bool _hasConfigWindow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Codec.NativeFieldInfoPtr__hasConfigWindow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Codec.NativeFieldInfoPtr__hasConfigWindow)) = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0001C848 File Offset: 0x0001AA48
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x0001C870 File Offset: 0x0001AA70
		public unsafe MediaApi _api
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Codec.NativeFieldInfoPtr__api);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Codec.NativeFieldInfoPtr__api)) = value;
			}
		}

		// Token: 0x0400049F RID: 1183
		private static readonly IntPtr NativeFieldInfoPtr__codecType;

		// Token: 0x040004A0 RID: 1184
		private static readonly IntPtr NativeFieldInfoPtr__index;

		// Token: 0x040004A1 RID: 1185
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x040004A2 RID: 1186
		private static readonly IntPtr NativeFieldInfoPtr__hasConfigWindow;

		// Token: 0x040004A3 RID: 1187
		private static readonly IntPtr NativeFieldInfoPtr__api;

		// Token: 0x040004A4 RID: 1188
		private static readonly IntPtr NativeMethodInfoPtr_get_CodecType_Public_get_CodecType_0;

		// Token: 0x040004A5 RID: 1189
		private static readonly IntPtr NativeMethodInfoPtr_get_Index_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040004A6 RID: 1190
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040004A7 RID: 1191
		private static readonly IntPtr NativeMethodInfoPtr_get_MediaApi_Public_Virtual_Final_New_get_MediaApi_0;

		// Token: 0x040004A8 RID: 1192
		private static readonly IntPtr NativeMethodInfoPtr_get_HasConfigwindow_Public_get_Boolean_0;

		// Token: 0x040004A9 RID: 1193
		private static readonly IntPtr NativeMethodInfoPtr_ShowConfigWindow_Public_Void_0;

		// Token: 0x040004AA RID: 1194
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CodecType_Int32_String_MediaApi_Boolean_0;
	}
}
