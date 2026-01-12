using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling.LowLevel.Unsafe;

namespace UnityEngine.Profiling
{
	// Token: 0x020006B6 RID: 1718
	public class Sampler : Object
	{
		// Token: 0x060023BF RID: 9151 RVA: 0x00071EA8 File Offset: 0x000700A8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Sampler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Sampler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sampler.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060023C0 RID: 9152 RVA: 0x00071EF4 File Offset: 0x000700F4
		public unsafe bool isValid
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 836811, RefRangeEnd = 836815, XrefRangeStart = 836808, XrefRangeEnd = 836811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sampler.NativeMethodInfoPtr_get_isValid_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x00071F44 File Offset: 0x00070144
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 836825, RefRangeEnd = 836829, XrefRangeStart = 836815, XrefRangeEnd = 836825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Recorder GetRecorder()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sampler.NativeMethodInfoPtr_GetRecorder_Public_Recorder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Recorder>(intPtr3) : null;
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x00071F9C File Offset: 0x0007019C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 836837, RefRangeEnd = 836839, XrefRangeStart = 836829, XrefRangeEnd = 836837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Sampler Get(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sampler.NativeMethodInfoPtr_Get_Public_Static_Sampler_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sampler>(intPtr3) : null;
			}
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x00071FFC File Offset: 0x000701FC
		// Note: this type is marked as 'beforefieldinit'.
		static Sampler()
		{
			Il2CppClassPointerStore<Sampler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Profiling", "Sampler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Sampler>.NativeClassPtr);
			Sampler.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sampler>.NativeClassPtr, "m_Ptr");
			Sampler.NativeFieldInfoPtr_s_InvalidSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sampler>.NativeClassPtr, "s_InvalidSampler");
			Sampler.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sampler>.NativeClassPtr, 100665969);
			Sampler.NativeMethodInfoPtr_get_isValid_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sampler>.NativeClassPtr, 100665971);
			Sampler.NativeMethodInfoPtr_GetRecorder_Public_Recorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sampler>.NativeClassPtr, 100665972);
			Sampler.NativeMethodInfoPtr_Get_Public_Static_Sampler_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sampler>.NativeClassPtr, 100665973);
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x000039F2 File Offset: 0x00001BF2
		public Sampler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060023C5 RID: 9157 RVA: 0x000720A4 File Offset: 0x000702A4
		// (set) Token: 0x060023C6 RID: 9158 RVA: 0x000720CC File Offset: 0x000702CC
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sampler.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sampler.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060023C7 RID: 9159 RVA: 0x000720F0 File Offset: 0x000702F0
		// (set) Token: 0x060023C8 RID: 9160 RVA: 0x0007211B File Offset: 0x0007031B
		public unsafe static Sampler s_InvalidSampler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Sampler.NativeFieldInfoPtr_s_InvalidSampler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Sampler.NativeFieldInfoPtr_s_InvalidSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x0000386C File Offset: 0x00001A6C
		public static int GetNames(List<string> names)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x060023CA RID: 9162 RVA: 0x00072130 File Offset: 0x00070330
		public string name
		{
			get
			{
				return Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility.Internal_GetName(this.m_Ptr);
			}
		}

		// Token: 0x040015FB RID: 5627
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x040015FC RID: 5628
		private static readonly IntPtr NativeFieldInfoPtr_s_InvalidSampler;

		// Token: 0x040015FD RID: 5629
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040015FE RID: 5630
		private static readonly IntPtr NativeMethodInfoPtr_get_isValid_Public_get_Boolean_0;

		// Token: 0x040015FF RID: 5631
		private static readonly IntPtr NativeMethodInfoPtr_GetRecorder_Public_Recorder_0;

		// Token: 0x04001600 RID: 5632
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_Sampler_String_0;
	}
}
