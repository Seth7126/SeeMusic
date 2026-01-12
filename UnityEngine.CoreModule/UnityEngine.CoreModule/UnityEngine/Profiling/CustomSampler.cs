using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Unity.Profiling.LowLevel.Unsafe;

namespace UnityEngine.Profiling
{
	// Token: 0x020006B7 RID: 1719
	public sealed class CustomSampler : Sampler
	{
		// Token: 0x060023CB RID: 9163 RVA: 0x00072150 File Offset: 0x00070350
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836839, XrefRangeEnd = 836847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomSampler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomSampler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomSampler.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x0007219C File Offset: 0x0007039C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 836858, RefRangeEnd = 836860, XrefRangeStart = 836847, XrefRangeEnd = 836858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CustomSampler Create(string name, bool collectGpuData = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref collectGpuData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomSampler.NativeMethodInfoPtr_Create_Public_Static_CustomSampler_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CustomSampler>(intPtr3) : null;
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x00072210 File Offset: 0x00070410
		// Note: this type is marked as 'beforefieldinit'.
		static CustomSampler()
		{
			Il2CppClassPointerStore<CustomSampler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Profiling", "CustomSampler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomSampler>.NativeClassPtr);
			CustomSampler.NativeFieldInfoPtr_s_InvalidCustomSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomSampler>.NativeClassPtr, "s_InvalidCustomSampler");
			CustomSampler.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomSampler>.NativeClassPtr, 100665975);
			CustomSampler.NativeMethodInfoPtr_Create_Public_Static_CustomSampler_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomSampler>.NativeClassPtr, 100665977);
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x0007227C File Offset: 0x0007047C
		public CustomSampler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x060023CF RID: 9167 RVA: 0x00072288 File Offset: 0x00070488
		// (set) Token: 0x060023D0 RID: 9168 RVA: 0x000722B3 File Offset: 0x000704B3
		public unsafe static CustomSampler s_InvalidCustomSampler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CustomSampler.NativeFieldInfoPtr_s_InvalidCustomSampler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CustomSampler.NativeFieldInfoPtr_s_InvalidCustomSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x000722C8 File Offset: 0x000704C8
		public void Begin()
		{
			Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility.BeginSample(base.m_Ptr);
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x000722D7 File Offset: 0x000704D7
		public void Begin(Object targetObject)
		{
			Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility.Internal_BeginWithObject(base.m_Ptr, targetObject);
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x000722E7 File Offset: 0x000704E7
		public void End()
		{
			Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility.EndSample(base.m_Ptr);
		}

		// Token: 0x04001601 RID: 5633
		private static readonly IntPtr NativeFieldInfoPtr_s_InvalidCustomSampler;

		// Token: 0x04001602 RID: 5634
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04001603 RID: 5635
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_CustomSampler_String_Boolean_0;
	}
}
