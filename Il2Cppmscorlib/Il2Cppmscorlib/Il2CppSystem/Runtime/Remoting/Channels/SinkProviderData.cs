using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Runtime.Remoting.Channels
{
	// Token: 0x0200046B RID: 1131
	public class SinkProviderData : Object
	{
		// Token: 0x060036D4 RID: 14036 RVA: 0x00131640 File Offset: 0x0012F840
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1323769, RefRangeEnd = 1323771, XrefRangeStart = 1323756, XrefRangeEnd = 1323769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SinkProviderData(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SinkProviderData>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SinkProviderData.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x060036D5 RID: 14037 RVA: 0x001316A4 File Offset: 0x0012F8A4
		public unsafe IList Children
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SinkProviderData.NativeMethodInfoPtr_get_Children_Public_get_IList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList>(intPtr3) : null;
			}
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x060036D6 RID: 14038 RVA: 0x001316FC File Offset: 0x0012F8FC
		public unsafe IDictionary Properties
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SinkProviderData.NativeMethodInfoPtr_get_Properties_Public_get_IDictionary_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr3) : null;
			}
		}

		// Token: 0x060036D7 RID: 14039 RVA: 0x00131754 File Offset: 0x0012F954
		// Note: this type is marked as 'beforefieldinit'.
		static SinkProviderData()
		{
			Il2CppClassPointerStore<SinkProviderData>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Channels", "SinkProviderData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SinkProviderData>.NativeClassPtr);
			SinkProviderData.NativeFieldInfoPtr_sinkName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SinkProviderData>.NativeClassPtr, "sinkName");
			SinkProviderData.NativeFieldInfoPtr_children = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SinkProviderData>.NativeClassPtr, "children");
			SinkProviderData.NativeFieldInfoPtr_properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SinkProviderData>.NativeClassPtr, "properties");
			SinkProviderData.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SinkProviderData>.NativeClassPtr, 100670968);
			SinkProviderData.NativeMethodInfoPtr_get_Children_Public_get_IList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SinkProviderData>.NativeClassPtr, 100670969);
			SinkProviderData.NativeMethodInfoPtr_get_Properties_Public_get_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SinkProviderData>.NativeClassPtr, 100670970);
		}

		// Token: 0x060036D8 RID: 14040 RVA: 0x0000215C File Offset: 0x0000035C
		public SinkProviderData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x060036D9 RID: 14041 RVA: 0x001317FC File Offset: 0x0012F9FC
		// (set) Token: 0x060036DA RID: 14042 RVA: 0x00131825 File Offset: 0x0012FA25
		public unsafe string sinkName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SinkProviderData.NativeFieldInfoPtr_sinkName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SinkProviderData.NativeFieldInfoPtr_sinkName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x060036DB RID: 14043 RVA: 0x0013184C File Offset: 0x0012FA4C
		// (set) Token: 0x060036DC RID: 14044 RVA: 0x00131880 File Offset: 0x0012FA80
		public unsafe ArrayList children
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SinkProviderData.NativeFieldInfoPtr_children);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SinkProviderData.NativeFieldInfoPtr_children), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x060036DD RID: 14045 RVA: 0x001318A8 File Offset: 0x0012FAA8
		// (set) Token: 0x060036DE RID: 14046 RVA: 0x001318DC File Offset: 0x0012FADC
		public unsafe Hashtable properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SinkProviderData.NativeFieldInfoPtr_properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SinkProviderData.NativeFieldInfoPtr_properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002F69 RID: 12137
		private static readonly IntPtr NativeFieldInfoPtr_sinkName;

		// Token: 0x04002F6A RID: 12138
		private static readonly IntPtr NativeFieldInfoPtr_children;

		// Token: 0x04002F6B RID: 12139
		private static readonly IntPtr NativeFieldInfoPtr_properties;

		// Token: 0x04002F6C RID: 12140
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04002F6D RID: 12141
		private static readonly IntPtr NativeMethodInfoPtr_get_Children_Public_get_IList_0;

		// Token: 0x04002F6E RID: 12142
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Public_get_IDictionary_0;
	}
}
