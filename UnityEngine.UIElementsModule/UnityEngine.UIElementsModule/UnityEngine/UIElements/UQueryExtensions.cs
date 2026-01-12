using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x020000DE RID: 222
	public static class UQueryExtensions : Object
	{
		// Token: 0x06000AD8 RID: 2776 RVA: 0x00037C80 File Offset: 0x00035E80
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 633518, RefRangeEnd = 633523, XrefRangeStart = 633388, XrefRangeEnd = 633518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T Q<T>(this VisualElement e, string name = null, string className = null) where T : VisualElement
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(className);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryExtensions.MethodInfoStoreGeneric_Q_Public_Static_T_VisualElement_String_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00037D08 File Offset: 0x00035F08
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 633580, RefRangeEnd = 633593, XrefRangeStart = 633523, XrefRangeEnd = 633580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VisualElement Q(this VisualElement e, string name = null, string className = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(className);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryExtensions.NativeMethodInfoPtr_Q_Public_Static_VisualElement_VisualElement_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00037D98 File Offset: 0x00035F98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633597, RefRangeEnd = 633598, XrefRangeStart = 633593, XrefRangeEnd = 633597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UQueryBuilder<T> Query<T>(this VisualElement e, string name = null, string className = null) where T : VisualElement
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(className);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryExtensions.MethodInfoStoreGeneric_Query_Public_Static_UQueryBuilder_1_T_VisualElement_String_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new UQueryBuilder<T>(intPtr);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x00037E1C File Offset: 0x0003601C
		// Note: this type is marked as 'beforefieldinit'.
		static UQueryExtensions()
		{
			Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UQueryExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr);
			UQueryExtensions.NativeFieldInfoPtr_SingleElementEmptyQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr, "SingleElementEmptyQuery");
			UQueryExtensions.NativeFieldInfoPtr_SingleElementNameQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr, "SingleElementNameQuery");
			UQueryExtensions.NativeFieldInfoPtr_SingleElementClassQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr, "SingleElementClassQuery");
			UQueryExtensions.NativeFieldInfoPtr_SingleElementNameAndClassQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr, "SingleElementNameAndClassQuery");
			UQueryExtensions.NativeFieldInfoPtr_SingleElementTypeQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr, "SingleElementTypeQuery");
			UQueryExtensions.NativeFieldInfoPtr_SingleElementTypeAndNameQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr, "SingleElementTypeAndNameQuery");
			UQueryExtensions.NativeFieldInfoPtr_SingleElementTypeAndClassQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr, "SingleElementTypeAndClassQuery");
			UQueryExtensions.NativeFieldInfoPtr_SingleElementTypeAndNameAndClassQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr, "SingleElementTypeAndNameAndClassQuery");
			UQueryExtensions.NativeMethodInfoPtr_Q_Public_Static_T_VisualElement_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr, 100664667);
			UQueryExtensions.NativeMethodInfoPtr_Q_Public_Static_VisualElement_VisualElement_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr, 100664668);
			UQueryExtensions.NativeMethodInfoPtr_Query_Public_Static_UQueryBuilder_1_T_VisualElement_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr, 100664669);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x000022B4 File Offset: 0x000004B4
		public UQueryExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x00037F28 File Offset: 0x00036128
		// (set) Token: 0x06000ADE RID: 2782 RVA: 0x00037F6B File Offset: 0x0003616B
		public unsafe static UQueryState<VisualElement> SingleElementEmptyQuery
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementEmptyQuery, intPtr);
				return new UQueryState<VisualElement>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementEmptyQuery, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x00037F88 File Offset: 0x00036188
		// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x00037FCB File Offset: 0x000361CB
		public unsafe static UQueryState<VisualElement> SingleElementNameQuery
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementNameQuery, intPtr);
				return new UQueryState<VisualElement>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementNameQuery, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x00037FE8 File Offset: 0x000361E8
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x0003802B File Offset: 0x0003622B
		public unsafe static UQueryState<VisualElement> SingleElementClassQuery
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementClassQuery, intPtr);
				return new UQueryState<VisualElement>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementClassQuery, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x00038048 File Offset: 0x00036248
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x0003808B File Offset: 0x0003628B
		public unsafe static UQueryState<VisualElement> SingleElementNameAndClassQuery
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementNameAndClassQuery, intPtr);
				return new UQueryState<VisualElement>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementNameAndClassQuery, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x000380A8 File Offset: 0x000362A8
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x000380EB File Offset: 0x000362EB
		public unsafe static UQueryState<VisualElement> SingleElementTypeQuery
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementTypeQuery, intPtr);
				return new UQueryState<VisualElement>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementTypeQuery, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x00038108 File Offset: 0x00036308
		// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x0003814B File Offset: 0x0003634B
		public unsafe static UQueryState<VisualElement> SingleElementTypeAndNameQuery
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementTypeAndNameQuery, intPtr);
				return new UQueryState<VisualElement>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementTypeAndNameQuery, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00038168 File Offset: 0x00036368
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x000381AB File Offset: 0x000363AB
		public unsafe static UQueryState<VisualElement> SingleElementTypeAndClassQuery
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementTypeAndClassQuery, intPtr);
				return new UQueryState<VisualElement>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementTypeAndClassQuery, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x000381C8 File Offset: 0x000363C8
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x0003820B File Offset: 0x0003640B
		public unsafe static UQueryState<VisualElement> SingleElementTypeAndNameAndClassQuery
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementTypeAndNameAndClassQuery, intPtr);
				return new UQueryState<VisualElement>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UQueryState<VisualElement>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UQueryExtensions.NativeFieldInfoPtr_SingleElementTypeAndNameAndClassQuery, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00003789 File Offset: 0x00001989
		public static VisualElement Q(VisualElement e, [Optional] string name, Il2CppStringArray classes)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00038225 File Offset: 0x00036425
		public static VisualElement Q(VisualElement e, [Optional] string name, params string[] classes)
		{
			return UQueryExtensions.Q(e, name, new Il2CppStringArray(classes));
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00003789 File Offset: 0x00001989
		public static VisualElement MandatoryQ(VisualElement e, string name, [Optional] string className)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x00003789 File Offset: 0x00001989
		public static UQueryBuilder<VisualElement> Query(VisualElement e, [Optional] string name, Il2CppStringArray classes)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0003823D File Offset: 0x0003643D
		public static UQueryBuilder<VisualElement> Query(VisualElement e, [Optional] string name, params string[] classes)
		{
			return UQueryExtensions.Query(e, name, new Il2CppStringArray(classes));
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x00038258 File Offset: 0x00036458
		public static UQueryBuilder<VisualElement> Query(VisualElement e)
		{
			bool flag = e == null;
			if (flag)
			{
				throw new ArgumentNullException("e");
			}
			return new UQueryBuilder<VisualElement>(e);
		}

		// Token: 0x040007D4 RID: 2004
		private static readonly IntPtr NativeFieldInfoPtr_SingleElementEmptyQuery;

		// Token: 0x040007D5 RID: 2005
		private static readonly IntPtr NativeFieldInfoPtr_SingleElementNameQuery;

		// Token: 0x040007D6 RID: 2006
		private static readonly IntPtr NativeFieldInfoPtr_SingleElementClassQuery;

		// Token: 0x040007D7 RID: 2007
		private static readonly IntPtr NativeFieldInfoPtr_SingleElementNameAndClassQuery;

		// Token: 0x040007D8 RID: 2008
		private static readonly IntPtr NativeFieldInfoPtr_SingleElementTypeQuery;

		// Token: 0x040007D9 RID: 2009
		private static readonly IntPtr NativeFieldInfoPtr_SingleElementTypeAndNameQuery;

		// Token: 0x040007DA RID: 2010
		private static readonly IntPtr NativeFieldInfoPtr_SingleElementTypeAndClassQuery;

		// Token: 0x040007DB RID: 2011
		private static readonly IntPtr NativeFieldInfoPtr_SingleElementTypeAndNameAndClassQuery;

		// Token: 0x040007DC RID: 2012
		private static readonly IntPtr NativeMethodInfoPtr_Q_Public_Static_T_VisualElement_String_String_0;

		// Token: 0x040007DD RID: 2013
		private static readonly IntPtr NativeMethodInfoPtr_Q_Public_Static_VisualElement_VisualElement_String_String_0;

		// Token: 0x040007DE RID: 2014
		private static readonly IntPtr NativeMethodInfoPtr_Query_Public_Static_UQueryBuilder_1_T_VisualElement_String_String_0;

		// Token: 0x020000DF RID: 223
		private sealed class MethodInfoStoreGeneric_Q_Public_Static_T_VisualElement_String_String_0<T>
		{
			// Token: 0x040007DF RID: 2015
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UQueryExtensions.NativeMethodInfoPtr_Q_Public_Static_T_VisualElement_String_String_0, Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E0 RID: 224
		private sealed class MethodInfoStoreGeneric_Query_Public_Static_UQueryBuilder_1_T_VisualElement_String_String_0<T>
		{
			// Token: 0x040007E0 RID: 2016
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UQueryExtensions.NativeMethodInfoPtr_Query_Public_Static_UQueryBuilder_1_T_VisualElement_String_String_0, Il2CppClassPointerStore<UQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E1 RID: 225
		public class MissingVisualElementException : Exception
		{
		}
	}
}
