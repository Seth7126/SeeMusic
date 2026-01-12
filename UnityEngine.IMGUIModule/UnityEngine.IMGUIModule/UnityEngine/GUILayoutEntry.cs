using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200006E RID: 110
	public class GUILayoutEntry : Object
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00018D84 File Offset: 0x00016F84
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x00018DDC File Offset: 0x00016FDC
		public unsafe GUIStyle style
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 663735, RefRangeEnd = 663753, XrefRangeStart = 663735, XrefRangeEnd = 663753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutEntry.NativeMethodInfoPtr_get_style_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1089473, RefRangeEnd = 1089476, XrefRangeStart = 1089472, XrefRangeEnd = 1089473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutEntry.NativeMethodInfoPtr_set_style_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x00018E38 File Offset: 0x00017038
		public unsafe virtual int marginLeft
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089476, XrefRangeEnd = 1089479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutEntry.NativeMethodInfoPtr_get_marginLeft_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x00018E94 File Offset: 0x00017094
		public unsafe virtual int marginRight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089479, XrefRangeEnd = 1089482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutEntry.NativeMethodInfoPtr_get_marginRight_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x00018EF0 File Offset: 0x000170F0
		public unsafe virtual int marginTop
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089482, XrefRangeEnd = 1089485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutEntry.NativeMethodInfoPtr_get_marginTop_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x00018F4C File Offset: 0x0001714C
		public unsafe virtual int marginBottom
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089485, XrefRangeEnd = 1089488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutEntry.NativeMethodInfoPtr_get_marginBottom_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00018FA8 File Offset: 0x000171A8
		public unsafe int marginHorizontal
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1089488, RefRangeEnd = 1089492, XrefRangeStart = 1089488, XrefRangeEnd = 1089488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutEntry.NativeMethodInfoPtr_get_marginHorizontal_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x00018FF8 File Offset: 0x000171F8
		public unsafe int marginVertical
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1089492, RefRangeEnd = 1089494, XrefRangeStart = 1089492, XrefRangeEnd = 1089492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutEntry.NativeMethodInfoPtr_get_marginVertical_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00019048 File Offset: 0x00017248
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1089505, RefRangeEnd = 1089509, XrefRangeStart = 1089494, XrefRangeEnd = 1089505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUILayoutEntry(float _minWidth, float _maxWidth, float _minHeight, float _maxHeight, GUIStyle _style)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref _minWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _maxWidth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _minHeight;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _maxHeight;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(_style);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutEntry.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x000190F8 File Offset: 0x000172F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1089517, RefRangeEnd = 1089519, XrefRangeStart = 1089509, XrefRangeEnd = 1089517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUILayoutEntry(float _minWidth, float _maxWidth, float _minHeight, float _maxHeight, GUIStyle _style, Il2CppReferenceArray<GUILayoutOption> options)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref _minWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _maxWidth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _minHeight;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _maxHeight;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(_style);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutEntry.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x000191C0 File Offset: 0x000173C0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CalcWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutEntry.NativeMethodInfoPtr_CalcWidth_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00019210 File Offset: 0x00017410
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CalcHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutEntry.NativeMethodInfoPtr_CalcHeight_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00019260 File Offset: 0x00017460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089519, XrefRangeEnd = 1089521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetHorizontal(float x, float width)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutEntry.NativeMethodInfoPtr_SetHorizontal_Public_Virtual_New_Void_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x000192D4 File Offset: 0x000174D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089521, XrefRangeEnd = 1089523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetVertical(float y, float height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref y;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutEntry.NativeMethodInfoPtr_SetVertical_Public_Virtual_New_Void_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00019348 File Offset: 0x00017548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089523, XrefRangeEnd = 1089530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ApplyStyleSettings(GUIStyle style)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(style);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutEntry.NativeMethodInfoPtr_ApplyStyleSettings_Protected_Virtual_New_Void_GUIStyle_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x000193AC File Offset: 0x000175AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089556, RefRangeEnd = 1089557, XrefRangeStart = 1089530, XrefRangeEnd = 1089556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ApplyOptions(Il2CppReferenceArray<GUILayoutOption> options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutEntry.NativeMethodInfoPtr_ApplyOptions_Public_Virtual_New_Void_Il2CppReferenceArray_1_GUILayoutOption_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00019410 File Offset: 0x00017610
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089695, RefRangeEnd = 1089696, XrefRangeStart = 1089557, XrefRangeEnd = 1089695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutEntry.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00019468 File Offset: 0x00017668
		// Note: this type is marked as 'beforefieldinit'.
		static GUILayoutEntry()
		{
			Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUILayoutEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr);
			GUILayoutEntry.NativeFieldInfoPtr_minWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, "minWidth");
			GUILayoutEntry.NativeFieldInfoPtr_maxWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, "maxWidth");
			GUILayoutEntry.NativeFieldInfoPtr_minHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, "minHeight");
			GUILayoutEntry.NativeFieldInfoPtr_maxHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, "maxHeight");
			GUILayoutEntry.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, "rect");
			GUILayoutEntry.NativeFieldInfoPtr_stretchWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, "stretchWidth");
			GUILayoutEntry.NativeFieldInfoPtr_stretchHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, "stretchHeight");
			GUILayoutEntry.NativeFieldInfoPtr_consideredForMargin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, "consideredForMargin");
			GUILayoutEntry.NativeFieldInfoPtr_m_Style = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, "m_Style");
			GUILayoutEntry.NativeFieldInfoPtr_kDummyRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, "kDummyRect");
			GUILayoutEntry.NativeFieldInfoPtr_indent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, "indent");
			GUILayoutEntry.NativeMethodInfoPtr_get_style_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663840);
			GUILayoutEntry.NativeMethodInfoPtr_set_style_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663841);
			GUILayoutEntry.NativeMethodInfoPtr_get_marginLeft_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663842);
			GUILayoutEntry.NativeMethodInfoPtr_get_marginRight_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663843);
			GUILayoutEntry.NativeMethodInfoPtr_get_marginTop_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663844);
			GUILayoutEntry.NativeMethodInfoPtr_get_marginBottom_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663845);
			GUILayoutEntry.NativeMethodInfoPtr_get_marginHorizontal_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663846);
			GUILayoutEntry.NativeMethodInfoPtr_get_marginVertical_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663847);
			GUILayoutEntry.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663848);
			GUILayoutEntry.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663849);
			GUILayoutEntry.NativeMethodInfoPtr_CalcWidth_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663850);
			GUILayoutEntry.NativeMethodInfoPtr_CalcHeight_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663851);
			GUILayoutEntry.NativeMethodInfoPtr_SetHorizontal_Public_Virtual_New_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663852);
			GUILayoutEntry.NativeMethodInfoPtr_SetVertical_Public_Virtual_New_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663853);
			GUILayoutEntry.NativeMethodInfoPtr_ApplyStyleSettings_Protected_Virtual_New_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663854);
			GUILayoutEntry.NativeMethodInfoPtr_ApplyOptions_Public_Virtual_New_Void_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663855);
			GUILayoutEntry.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutEntry>.NativeClassPtr, 100663856);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x000036CA File Offset: 0x000018CA
		public GUILayoutEntry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x000196C8 File Offset: 0x000178C8
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x000196F0 File Offset: 0x000178F0
		public unsafe float minWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_minWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_minWidth)) = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00019714 File Offset: 0x00017914
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x0001973C File Offset: 0x0001793C
		public unsafe float maxWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_maxWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_maxWidth)) = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x00019760 File Offset: 0x00017960
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x00019788 File Offset: 0x00017988
		public unsafe float minHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_minHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_minHeight)) = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x000197AC File Offset: 0x000179AC
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x000197D4 File Offset: 0x000179D4
		public unsafe float maxHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_maxHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_maxHeight)) = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x000197F8 File Offset: 0x000179F8
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x00019820 File Offset: 0x00017A20
		public unsafe Rect rect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_rect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_rect)) = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x00019844 File Offset: 0x00017A44
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x0001986C File Offset: 0x00017A6C
		public unsafe int stretchWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_stretchWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_stretchWidth)) = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x00019890 File Offset: 0x00017A90
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x000198B8 File Offset: 0x00017AB8
		public unsafe int stretchHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_stretchHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_stretchHeight)) = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x000198DC File Offset: 0x00017ADC
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x00019904 File Offset: 0x00017B04
		public unsafe bool consideredForMargin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_consideredForMargin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_consideredForMargin)) = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x00019928 File Offset: 0x00017B28
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x0001995C File Offset: 0x00017B5C
		public unsafe GUIStyle m_Style
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_m_Style);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutEntry.NativeFieldInfoPtr_m_Style), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x00019984 File Offset: 0x00017B84
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x000199A2 File Offset: 0x00017BA2
		public unsafe static Rect kDummyRect
		{
			get
			{
				Rect rect;
				IL2CPP.il2cpp_field_static_get_value(GUILayoutEntry.NativeFieldInfoPtr_kDummyRect, (void*)(&rect));
				return rect;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUILayoutEntry.NativeFieldInfoPtr_kDummyRect, (void*)(&value));
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x000199B4 File Offset: 0x00017BB4
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x000199D2 File Offset: 0x00017BD2
		public unsafe static int indent
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(GUILayoutEntry.NativeFieldInfoPtr_indent, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUILayoutEntry.NativeFieldInfoPtr_indent, (void*)(&value));
			}
		}

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeFieldInfoPtr_minWidth;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeFieldInfoPtr_maxWidth;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeFieldInfoPtr_minHeight;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeFieldInfoPtr_maxHeight;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeFieldInfoPtr_rect;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeFieldInfoPtr_stretchWidth;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeFieldInfoPtr_stretchHeight;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeFieldInfoPtr_consideredForMargin;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeFieldInfoPtr_m_Style;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeFieldInfoPtr_kDummyRect;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeFieldInfoPtr_indent;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeMethodInfoPtr_get_style_Public_get_GUIStyle_0;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeMethodInfoPtr_set_style_Public_set_Void_GUIStyle_0;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr_get_marginLeft_Public_Virtual_New_get_Int32_0;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeMethodInfoPtr_get_marginRight_Public_Virtual_New_get_Int32_0;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeMethodInfoPtr_get_marginTop_Public_Virtual_New_get_Int32_0;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeMethodInfoPtr_get_marginBottom_Public_Virtual_New_get_Int32_0;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeMethodInfoPtr_get_marginHorizontal_Public_get_Int32_0;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr_get_marginVertical_Public_get_Int32_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_GUIStyle_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_CalcWidth_Public_Virtual_New_Void_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr_CalcHeight_Public_Virtual_New_Void_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_SetHorizontal_Public_Virtual_New_Void_Single_Single_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeMethodInfoPtr_SetVertical_Public_Virtual_New_Void_Single_Single_0;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyleSettings_Protected_Virtual_New_Void_GUIStyle_0;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeMethodInfoPtr_ApplyOptions_Public_Virtual_New_Void_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
