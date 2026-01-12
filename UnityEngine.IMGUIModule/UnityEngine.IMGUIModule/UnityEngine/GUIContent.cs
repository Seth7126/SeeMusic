using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000036 RID: 54
	[Serializable]
	public class GUIContent : Object
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00009F0C File Offset: 0x0000810C
		// (set) Token: 0x060001DE RID: 478 RVA: 0x00009F58 File Offset: 0x00008158
		public unsafe string text
		{
			[CallerCount(169)]
			[CachedScanResults(RefRangeStart = 621782, RefRangeEnd = 621951, XrefRangeStart = 621782, XrefRangeEnd = 621951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr_get_text_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr_set_text_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000A7E0 File Offset: 0x000089E0
		// (set) Token: 0x060001DF RID: 479 RVA: 0x00009FB4 File Offset: 0x000081B4
		public unsafe Texture image
		{
			get
			{
				return this.m_Image;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr_set_image_Public_set_Void_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000A010 File Offset: 0x00008210
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x0000A05C File Offset: 0x0000825C
		public unsafe string tooltip
		{
			[CallerCount(80)]
			[CachedScanResults(RefRangeStart = 652911, RefRangeEnd = 652991, XrefRangeStart = 652911, XrefRangeEnd = 652991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr_get_tooltip_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr_set_tooltip_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000A0B8 File Offset: 0x000082B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1084531, RefRangeEnd = 1084532, XrefRangeStart = 1084525, XrefRangeEnd = 1084531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIContent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUIContent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000A104 File Offset: 0x00008304
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1084535, RefRangeEnd = 1084542, XrefRangeStart = 1084532, XrefRangeEnd = 1084535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIContent(string text)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUIContent>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000A168 File Offset: 0x00008368
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1084545, RefRangeEnd = 1084547, XrefRangeStart = 1084542, XrefRangeEnd = 1084545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIContent(Texture image)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUIContent>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(image);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr__ctor_Public_Void_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000A1CC File Offset: 0x000083CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1084556, RefRangeEnd = 1084558, XrefRangeStart = 1084547, XrefRangeEnd = 1084556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIContent(string text, Texture image, string tooltip)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUIContent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(image);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(tooltip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr__ctor_Public_Void_String_Texture_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000A260 File Offset: 0x00008460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1084568, RefRangeEnd = 1084569, XrefRangeStart = 1084558, XrefRangeEnd = 1084568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIContent(GUIContent src)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUIContent>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr__ctor_Public_Void_GUIContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000A2C4 File Offset: 0x000084C4
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 1084579, RefRangeEnd = 1084599, XrefRangeStart = 1084569, XrefRangeEnd = 1084579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUIContent Temp(string t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr_Temp_Internal_Static_GUIContent_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIContent>(intPtr3) : null;
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000A324 File Offset: 0x00008524
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1084618, RefRangeEnd = 1084620, XrefRangeStart = 1084599, XrefRangeEnd = 1084618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearStaticCache()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr_ClearStaticCache_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000A358 File Offset: 0x00008558
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1084640, RefRangeEnd = 1084642, XrefRangeStart = 1084620, XrefRangeEnd = 1084640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<GUIContent> Temp(Il2CppStringArray texts)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIContent.NativeMethodInfoPtr_Temp_Internal_Static_Il2CppReferenceArray_1_GUIContent_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GUIContent>>(intPtr3) : null;
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000A3B8 File Offset: 0x000085B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084642, XrefRangeEnd = 1084643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUIContent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000A410 File Offset: 0x00008610
		// Note: this type is marked as 'beforefieldinit'.
		static GUIContent()
		{
			Il2CppClassPointerStore<GUIContent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUIContent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUIContent>.NativeClassPtr);
			GUIContent.NativeFieldInfoPtr_m_Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, "m_Text");
			GUIContent.NativeFieldInfoPtr_m_Image = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, "m_Image");
			GUIContent.NativeFieldInfoPtr_m_Tooltip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, "m_Tooltip");
			GUIContent.NativeFieldInfoPtr_s_Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, "s_Text");
			GUIContent.NativeFieldInfoPtr_s_Image = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, "s_Image");
			GUIContent.NativeFieldInfoPtr_s_TextImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, "s_TextImage");
			GUIContent.NativeFieldInfoPtr_none = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, "none");
			GUIContent.NativeMethodInfoPtr_get_text_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663488);
			GUIContent.NativeMethodInfoPtr_set_text_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663489);
			GUIContent.NativeMethodInfoPtr_set_image_Public_set_Void_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663490);
			GUIContent.NativeMethodInfoPtr_get_tooltip_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663491);
			GUIContent.NativeMethodInfoPtr_set_tooltip_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663492);
			GUIContent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663493);
			GUIContent.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663494);
			GUIContent.NativeMethodInfoPtr__ctor_Public_Void_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663495);
			GUIContent.NativeMethodInfoPtr__ctor_Public_Void_String_Texture_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663496);
			GUIContent.NativeMethodInfoPtr__ctor_Public_Void_GUIContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663497);
			GUIContent.NativeMethodInfoPtr_Temp_Internal_Static_GUIContent_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663498);
			GUIContent.NativeMethodInfoPtr_ClearStaticCache_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663499);
			GUIContent.NativeMethodInfoPtr_Temp_Internal_Static_Il2CppReferenceArray_1_GUIContent_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663500);
			GUIContent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIContent>.NativeClassPtr, 100663501);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x000036CA File Offset: 0x000018CA
		public GUIContent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000A5E4 File Offset: 0x000087E4
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000A60D File Offset: 0x0000880D
		public unsafe string m_Text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIContent.NativeFieldInfoPtr_m_Text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIContent.NativeFieldInfoPtr_m_Text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000A634 File Offset: 0x00008834
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000A668 File Offset: 0x00008868
		public unsafe Texture m_Image
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIContent.NativeFieldInfoPtr_m_Image);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIContent.NativeFieldInfoPtr_m_Image), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000A690 File Offset: 0x00008890
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000A6B9 File Offset: 0x000088B9
		public unsafe string m_Tooltip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIContent.NativeFieldInfoPtr_m_Tooltip);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIContent.NativeFieldInfoPtr_m_Tooltip), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000A6E0 File Offset: 0x000088E0
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000A70B File Offset: 0x0000890B
		public unsafe static GUIContent s_Text
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIContent.NativeFieldInfoPtr_s_Text, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIContent>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIContent.NativeFieldInfoPtr_s_Text, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000A720 File Offset: 0x00008920
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000A74B File Offset: 0x0000894B
		public unsafe static GUIContent s_Image
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIContent.NativeFieldInfoPtr_s_Image, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIContent>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIContent.NativeFieldInfoPtr_s_Image, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000A760 File Offset: 0x00008960
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000A78B File Offset: 0x0000898B
		public unsafe static GUIContent s_TextImage
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIContent.NativeFieldInfoPtr_s_TextImage, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIContent>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIContent.NativeFieldInfoPtr_s_TextImage, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000A7A0 File Offset: 0x000089A0
		// (set) Token: 0x060001FA RID: 506 RVA: 0x0000A7CB File Offset: 0x000089CB
		public unsafe static GUIContent none
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIContent.NativeFieldInfoPtr_none, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIContent>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIContent.NativeFieldInfoPtr_none, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000A7F8 File Offset: 0x000089F8
		public int hash
		{
			get
			{
				int num = 0;
				bool flag = !string.IsNullOrEmpty(this.m_Text);
				if (flag)
				{
					num = this.m_Text.GetHashCode() * 37;
				}
				return num;
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000A830 File Offset: 0x00008A30
		public static GUIContent Temp(string t, string tooltip)
		{
			GUIContent.s_Text.m_Text = t;
			GUIContent.s_Text.m_Tooltip = tooltip;
			return GUIContent.s_Text;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000A860 File Offset: 0x00008A60
		public static GUIContent Temp(Texture i)
		{
			GUIContent.s_Image.m_Image = i;
			GUIContent.s_Image.m_Tooltip = string.Empty;
			return GUIContent.s_Image;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000A894 File Offset: 0x00008A94
		public static GUIContent Temp(Texture i, string tooltip)
		{
			GUIContent.s_Image.m_Image = i;
			GUIContent.s_Image.m_Tooltip = tooltip;
			return GUIContent.s_Image;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000A8C4 File Offset: 0x00008AC4
		public static GUIContent Temp(string t, Texture i)
		{
			GUIContent.s_TextImage.m_Text = t;
			GUIContent.s_TextImage.m_Image = i;
			return GUIContent.s_TextImage;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000A8F4 File Offset: 0x00008AF4
		public static Il2CppReferenceArray<GUIContent> Temp(Il2CppReferenceArray<Texture> images)
		{
			Il2CppReferenceArray<GUIContent> il2CppReferenceArray = new Il2CppReferenceArray<GUIContent>((long)images.Length);
			for (int i = 0; i < images.Length; i++)
			{
				il2CppReferenceArray[i] = new GUIContent(images[i]);
			}
			return il2CppReferenceArray;
		}

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeFieldInfoPtr_m_Text;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeFieldInfoPtr_m_Image;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeFieldInfoPtr_m_Tooltip;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeFieldInfoPtr_s_Text;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeFieldInfoPtr_s_Image;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeFieldInfoPtr_s_TextImage;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeFieldInfoPtr_none;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_get_text_Public_get_String_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_set_text_Public_set_Void_String_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_set_image_Public_set_Void_Texture_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr_get_tooltip_Public_get_String_0;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeMethodInfoPtr_set_tooltip_Public_set_Void_String_0;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Texture_0;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Texture_String_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GUIContent_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr_Temp_Internal_Static_GUIContent_String_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_ClearStaticCache_Internal_Static_Void_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_Temp_Internal_Static_Il2CppReferenceArray_1_GUIContent_Il2CppStringArray_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
