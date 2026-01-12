using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Xml;

namespace Il2CppSystem.Data
{
	// Token: 0x02000099 RID: 153
	public sealed class XmlIgnoreNamespaceReader : XmlNodeReader
	{
		// Token: 0x06000C8B RID: 3211 RVA: 0x00049EB0 File Offset: 0x000480B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 701794, RefRangeEnd = 701795, XrefRangeStart = 701785, XrefRangeEnd = 701794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlIgnoreNamespaceReader(XmlDocument xdoc, Il2CppStringArray namespacesToIgnore)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlIgnoreNamespaceReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xdoc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(namespacesToIgnore);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlIgnoreNamespaceReader.NativeMethodInfoPtr__ctor_Internal_Void_XmlDocument_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00049F2C File Offset: 0x0004812C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 701795, XrefRangeEnd = 701799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MoveToFirstAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlIgnoreNamespaceReader.NativeMethodInfoPtr_MoveToFirstAttribute_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00049F7C File Offset: 0x0004817C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 701799, XrefRangeEnd = 701810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MoveToNextAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlIgnoreNamespaceReader.NativeMethodInfoPtr_MoveToNextAttribute_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00049FCC File Offset: 0x000481CC
		// Note: this type is marked as 'beforefieldinit'.
		static XmlIgnoreNamespaceReader()
		{
			Il2CppClassPointerStore<XmlIgnoreNamespaceReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "XmlIgnoreNamespaceReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlIgnoreNamespaceReader>.NativeClassPtr);
			XmlIgnoreNamespaceReader.NativeFieldInfoPtr__namespacesToIgnore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlIgnoreNamespaceReader>.NativeClassPtr, "_namespacesToIgnore");
			XmlIgnoreNamespaceReader.NativeMethodInfoPtr__ctor_Internal_Void_XmlDocument_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlIgnoreNamespaceReader>.NativeClassPtr, 100665217);
			XmlIgnoreNamespaceReader.NativeMethodInfoPtr_MoveToFirstAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlIgnoreNamespaceReader>.NativeClassPtr, 100665218);
			XmlIgnoreNamespaceReader.NativeMethodInfoPtr_MoveToNextAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlIgnoreNamespaceReader>.NativeClassPtr, 100665219);
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0004A04C File Offset: 0x0004824C
		public XmlIgnoreNamespaceReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x0004A058 File Offset: 0x00048258
		// (set) Token: 0x06000C91 RID: 3217 RVA: 0x0004A08C File Offset: 0x0004828C
		public unsafe List<string> _namespacesToIgnore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlIgnoreNamespaceReader.NativeFieldInfoPtr__namespacesToIgnore);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlIgnoreNamespaceReader.NativeFieldInfoPtr__namespacesToIgnore), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A5F RID: 2655
		private static readonly IntPtr NativeFieldInfoPtr__namespacesToIgnore;

		// Token: 0x04000A60 RID: 2656
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlDocument_Il2CppStringArray_0;

		// Token: 0x04000A61 RID: 2657
		private static readonly IntPtr NativeMethodInfoPtr_MoveToFirstAttribute_Public_Virtual_Boolean_0;

		// Token: 0x04000A62 RID: 2658
		private static readonly IntPtr NativeMethodInfoPtr_MoveToNextAttribute_Public_Virtual_Boolean_0;
	}
}
