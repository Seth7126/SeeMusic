using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200010F RID: 271
	public class XmlCustomFormatter : Object
	{
		// Token: 0x06001630 RID: 5680 RVA: 0x0007C3CC File Offset: 0x0007A5CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516091, XrefRangeEnd = 516125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FromEnum(long value, Il2CppStringArray values, Il2CppStructArray<long> ids, string typeName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ids);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCustomFormatter.NativeMethodInfoPtr_FromEnum_Internal_Static_String_Int64_Il2CppStringArray_Il2CppStructArray_1_Int64_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x0007C464 File Offset: 0x0007A664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516125, XrefRangeEnd = 516129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FromXmlName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCustomFormatter.NativeMethodInfoPtr_FromXmlName_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x0007C4B8 File Offset: 0x0007A6B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516129, XrefRangeEnd = 516133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FromXmlNCName(string ncName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ncName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCustomFormatter.NativeMethodInfoPtr_FromXmlNCName_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x0007C50C File Offset: 0x0007A70C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 516185, RefRangeEnd = 516189, XrefRangeStart = 516133, XrefRangeEnd = 516185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToXmlString(TypeData type, Object value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCustomFormatter.NativeMethodInfoPtr_ToXmlString_Internal_Static_String_TypeData_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x0007C578 File Offset: 0x0007A778
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 516248, RefRangeEnd = 516250, XrefRangeStart = 516189, XrefRangeEnd = 516248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object FromXmlString(TypeData type, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCustomFormatter.NativeMethodInfoPtr_FromXmlString_Internal_Static_Object_TypeData_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001635 RID: 5685 RVA: 0x0007C5F0 File Offset: 0x0007A7F0
		// Note: this type is marked as 'beforefieldinit'.
		static XmlCustomFormatter()
		{
			Il2CppClassPointerStore<XmlCustomFormatter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlCustomFormatter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlCustomFormatter>.NativeClassPtr);
			XmlCustomFormatter.NativeFieldInfoPtr_allTimeFormats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlCustomFormatter>.NativeClassPtr, "allTimeFormats");
			XmlCustomFormatter.NativeMethodInfoPtr_FromEnum_Internal_Static_String_Int64_Il2CppStringArray_Il2CppStructArray_1_Int64_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCustomFormatter>.NativeClassPtr, 100666483);
			XmlCustomFormatter.NativeMethodInfoPtr_FromXmlName_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCustomFormatter>.NativeClassPtr, 100666484);
			XmlCustomFormatter.NativeMethodInfoPtr_FromXmlNCName_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCustomFormatter>.NativeClassPtr, 100666485);
			XmlCustomFormatter.NativeMethodInfoPtr_ToXmlString_Internal_Static_String_TypeData_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCustomFormatter>.NativeClassPtr, 100666486);
			XmlCustomFormatter.NativeMethodInfoPtr_FromXmlString_Internal_Static_Object_TypeData_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCustomFormatter>.NativeClassPtr, 100666487);
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlCustomFormatter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06001637 RID: 5687 RVA: 0x0007C698 File Offset: 0x0007A898
		// (set) Token: 0x06001638 RID: 5688 RVA: 0x0007C6C3 File Offset: 0x0007A8C3
		public unsafe static Il2CppStringArray allTimeFormats
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlCustomFormatter.NativeFieldInfoPtr_allTimeFormats, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlCustomFormatter.NativeFieldInfoPtr_allTimeFormats, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001297 RID: 4759
		private static readonly IntPtr NativeFieldInfoPtr_allTimeFormats;

		// Token: 0x04001298 RID: 4760
		private static readonly IntPtr NativeMethodInfoPtr_FromEnum_Internal_Static_String_Int64_Il2CppStringArray_Il2CppStructArray_1_Int64_String_0;

		// Token: 0x04001299 RID: 4761
		private static readonly IntPtr NativeMethodInfoPtr_FromXmlName_Internal_Static_String_String_0;

		// Token: 0x0400129A RID: 4762
		private static readonly IntPtr NativeMethodInfoPtr_FromXmlNCName_Internal_Static_String_String_0;

		// Token: 0x0400129B RID: 4763
		private static readonly IntPtr NativeMethodInfoPtr_ToXmlString_Internal_Static_String_TypeData_Object_0;

		// Token: 0x0400129C RID: 4764
		private static readonly IntPtr NativeMethodInfoPtr_FromXmlString_Internal_Static_Object_TypeData_String_0;
	}
}
