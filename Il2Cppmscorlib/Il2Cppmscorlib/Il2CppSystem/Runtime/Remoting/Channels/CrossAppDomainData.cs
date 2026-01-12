using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Channels
{
	// Token: 0x0200045E RID: 1118
	[Serializable]
	public class CrossAppDomainData : Object
	{
		// Token: 0x06003683 RID: 13955 RVA: 0x001300AC File Offset: 0x0012E2AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1323525, RefRangeEnd = 1323526, XrefRangeStart = 1323515, XrefRangeEnd = 1323525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CrossAppDomainData(int domainId)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CrossAppDomainData>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref domainId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossAppDomainData.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06003684 RID: 13956 RVA: 0x0013010C File Offset: 0x0012E30C
		public unsafe int DomainID
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossAppDomainData.NativeMethodInfoPtr_get_DomainID_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06003685 RID: 13957 RVA: 0x0013015C File Offset: 0x0012E35C
		public unsafe string ProcessID
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossAppDomainData.NativeMethodInfoPtr_get_ProcessID_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x001301A8 File Offset: 0x0012E3A8
		// Note: this type is marked as 'beforefieldinit'.
		static CrossAppDomainData()
		{
			Il2CppClassPointerStore<CrossAppDomainData>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Channels", "CrossAppDomainData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CrossAppDomainData>.NativeClassPtr);
			CrossAppDomainData.NativeFieldInfoPtr__ContextID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CrossAppDomainData>.NativeClassPtr, "_ContextID");
			CrossAppDomainData.NativeFieldInfoPtr__DomainID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CrossAppDomainData>.NativeClassPtr, "_DomainID");
			CrossAppDomainData.NativeFieldInfoPtr__processGuid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CrossAppDomainData>.NativeClassPtr, "_processGuid");
			CrossAppDomainData.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainData>.NativeClassPtr, 100670934);
			CrossAppDomainData.NativeMethodInfoPtr_get_DomainID_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainData>.NativeClassPtr, 100670935);
			CrossAppDomainData.NativeMethodInfoPtr_get_ProcessID_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainData>.NativeClassPtr, 100670936);
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x0000215C File Offset: 0x0000035C
		public CrossAppDomainData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06003688 RID: 13960 RVA: 0x00130250 File Offset: 0x0012E450
		// (set) Token: 0x06003689 RID: 13961 RVA: 0x00130284 File Offset: 0x0012E484
		public unsafe Object _ContextID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossAppDomainData.NativeFieldInfoPtr__ContextID);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossAppDomainData.NativeFieldInfoPtr__ContextID), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x0600368A RID: 13962 RVA: 0x001302AC File Offset: 0x0012E4AC
		// (set) Token: 0x0600368B RID: 13963 RVA: 0x001302D4 File Offset: 0x0012E4D4
		public unsafe int _DomainID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossAppDomainData.NativeFieldInfoPtr__DomainID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossAppDomainData.NativeFieldInfoPtr__DomainID)) = value;
			}
		}

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x0600368C RID: 13964 RVA: 0x001302F8 File Offset: 0x0012E4F8
		// (set) Token: 0x0600368D RID: 13965 RVA: 0x00130321 File Offset: 0x0012E521
		public unsafe string _processGuid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossAppDomainData.NativeFieldInfoPtr__processGuid);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossAppDomainData.NativeFieldInfoPtr__processGuid), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002F3E RID: 12094
		private static readonly IntPtr NativeFieldInfoPtr__ContextID;

		// Token: 0x04002F3F RID: 12095
		private static readonly IntPtr NativeFieldInfoPtr__DomainID;

		// Token: 0x04002F40 RID: 12096
		private static readonly IntPtr NativeFieldInfoPtr__processGuid;

		// Token: 0x04002F41 RID: 12097
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x04002F42 RID: 12098
		private static readonly IntPtr NativeMethodInfoPtr_get_DomainID_Internal_get_Int32_0;

		// Token: 0x04002F43 RID: 12099
		private static readonly IntPtr NativeMethodInfoPtr_get_ProcessID_Internal_get_String_0;
	}
}
