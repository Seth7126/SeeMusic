using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000396 RID: 918
	public class InstanceData : Object
	{
		// Token: 0x0600336E RID: 13166 RVA: 0x001054E4 File Offset: 0x001036E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620063, XrefRangeEnd = 620066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InstanceData(string instanceName, CounterSample sample)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstanceData>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(instanceName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sample;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceData.NativeMethodInfoPtr__ctor_Public_Void_String_CounterSample_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x0600336F RID: 13167 RVA: 0x0010555C File Offset: 0x0010375C
		public unsafe string InstanceName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620066, XrefRangeEnd = 620069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceData.NativeMethodInfoPtr_get_InstanceName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06003370 RID: 13168 RVA: 0x001055A8 File Offset: 0x001037A8
		public unsafe long RawValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620069, XrefRangeEnd = 620072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceData.NativeMethodInfoPtr_get_RawValue_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06003371 RID: 13169 RVA: 0x001055F8 File Offset: 0x001037F8
		public unsafe CounterSample Sample
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620072, XrefRangeEnd = 620075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceData.NativeMethodInfoPtr_get_Sample_Public_get_CounterSample_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003372 RID: 13170 RVA: 0x00105648 File Offset: 0x00103848
		// Note: this type is marked as 'beforefieldinit'.
		static InstanceData()
		{
			Il2CppClassPointerStore<InstanceData>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "InstanceData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstanceData>.NativeClassPtr);
			InstanceData.NativeMethodInfoPtr__ctor_Public_Void_String_CounterSample_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceData>.NativeClassPtr, 100669650);
			InstanceData.NativeMethodInfoPtr_get_InstanceName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceData>.NativeClassPtr, 100669651);
			InstanceData.NativeMethodInfoPtr_get_RawValue_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceData>.NativeClassPtr, 100669652);
			InstanceData.NativeMethodInfoPtr_get_Sample_Public_get_CounterSample_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceData>.NativeClassPtr, 100669653);
		}

		// Token: 0x06003373 RID: 13171 RVA: 0x0000257C File Offset: 0x0000077C
		public InstanceData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040027DD RID: 10205
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_CounterSample_0;

		// Token: 0x040027DE RID: 10206
		private static readonly IntPtr NativeMethodInfoPtr_get_InstanceName_Public_get_String_0;

		// Token: 0x040027DF RID: 10207
		private static readonly IntPtr NativeMethodInfoPtr_get_RawValue_Public_get_Int64_0;

		// Token: 0x040027E0 RID: 10208
		private static readonly IntPtr NativeMethodInfoPtr_get_Sample_Public_get_CounterSample_0;
	}
}
