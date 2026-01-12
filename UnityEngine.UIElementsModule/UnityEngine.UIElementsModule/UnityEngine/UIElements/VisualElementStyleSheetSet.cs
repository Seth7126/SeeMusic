using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020000F7 RID: 247
	public sealed class VisualElementStyleSheetSet : ValueType
	{
		// Token: 0x06000B7D RID: 2941 RVA: 0x0003A9A8 File Offset: 0x00038BA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElementStyleSheetSet(VisualElement element)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElementStyleSheetSet>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementStyleSheetSet.NativeMethodInfoPtr__ctor_Internal_Void_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0003AA10 File Offset: 0x00038C10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 634119, RefRangeEnd = 634122, XrefRangeStart = 634109, XrefRangeEnd = 634119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(StyleSheet styleSheet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(styleSheet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementStyleSheetSet.NativeMethodInfoPtr_Add_Public_Void_StyleSheet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0003AA70 File Offset: 0x00038C70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634132, RefRangeEnd = 634133, XrefRangeStart = 634122, XrefRangeEnd = 634132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Remove(StyleSheet styleSheet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(styleSheet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementStyleSheetSet.NativeMethodInfoPtr_Remove_Public_Boolean_StyleSheet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0003AADC File Offset: 0x00038CDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(VisualElementStyleSheetSet other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementStyleSheetSet.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VisualElementStyleSheetSet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x0003AB50 File Offset: 0x00038D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634133, XrefRangeEnd = 634137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementStyleSheetSet.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0003ABBC File Offset: 0x00038DBC
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementStyleSheetSet.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0003AC14 File Offset: 0x00038E14
		// Note: this type is marked as 'beforefieldinit'.
		static VisualElementStyleSheetSet()
		{
			Il2CppClassPointerStore<VisualElementStyleSheetSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualElementStyleSheetSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElementStyleSheetSet>.NativeClassPtr);
			VisualElementStyleSheetSet.NativeFieldInfoPtr_m_Element = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementStyleSheetSet>.NativeClassPtr, "m_Element");
			VisualElementStyleSheetSet.NativeMethodInfoPtr__ctor_Internal_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementStyleSheetSet>.NativeClassPtr, 100664733);
			VisualElementStyleSheetSet.NativeMethodInfoPtr_Add_Public_Void_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementStyleSheetSet>.NativeClassPtr, 100664734);
			VisualElementStyleSheetSet.NativeMethodInfoPtr_Remove_Public_Boolean_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementStyleSheetSet>.NativeClassPtr, 100664735);
			VisualElementStyleSheetSet.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VisualElementStyleSheetSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementStyleSheetSet>.NativeClassPtr, 100664736);
			VisualElementStyleSheetSet.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementStyleSheetSet>.NativeClassPtr, 100664737);
			VisualElementStyleSheetSet.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementStyleSheetSet>.NativeClassPtr, 100664738);
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0000679C File Offset: 0x0000499C
		public VisualElementStyleSheetSet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0003ACD0 File Offset: 0x00038ED0
		public VisualElementStyleSheetSet()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElementStyleSheetSet>.NativeClassPtr))
		{
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x0003ACE4 File Offset: 0x00038EE4
		// (set) Token: 0x06000B87 RID: 2951 RVA: 0x0003AD18 File Offset: 0x00038F18
		public unsafe VisualElement m_Element
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementStyleSheetSet.NativeFieldInfoPtr_m_Element);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementStyleSheetSet.NativeFieldInfoPtr_m_Element), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0003AD40 File Offset: 0x00038F40
		public void Clear()
		{
			bool flag = this.m_Element.styleSheetList == null;
			if (!flag)
			{
				this.m_Element.styleSheetList = null;
				this.m_Element.IncrementVersion(VersionChangeType.StyleSheet);
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00003789 File Offset: 0x00001989
		public void Swap(StyleSheet old, StyleSheet @new)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x00003789 File Offset: 0x00001989
		public bool Contains(StyleSheet styleSheet)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x0003AD7C File Offset: 0x00038F7C
		public int count
		{
			get
			{
				bool flag = this.m_Element.styleSheetList == null;
				int num;
				if (flag)
				{
					num = 0;
				}
				else
				{
					num = this.m_Element.styleSheetList.Count;
				}
				return num;
			}
		}

		// Token: 0x17000353 RID: 851
		public StyleSheet this[int index]
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0003ADB4 File Offset: 0x00038FB4
		public static bool operator ==(VisualElementStyleSheetSet left, VisualElementStyleSheetSet right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0003ADD0 File Offset: 0x00038FD0
		public static bool operator !=(VisualElementStyleSheetSet left, VisualElementStyleSheetSet right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000864 RID: 2148
		private static readonly IntPtr NativeFieldInfoPtr_m_Element;

		// Token: 0x04000865 RID: 2149
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_VisualElement_0;

		// Token: 0x04000866 RID: 2150
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_StyleSheet_0;

		// Token: 0x04000867 RID: 2151
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Boolean_StyleSheet_0;

		// Token: 0x04000868 RID: 2152
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VisualElementStyleSheetSet_0;

		// Token: 0x04000869 RID: 2153
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400086A RID: 2154
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
