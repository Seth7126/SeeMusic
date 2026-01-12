using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using UnityEngine.Profiling;

namespace UnityEngine.Rendering
{
	// Token: 0x020000F6 RID: 246
	public class ProfilingSampler : Object
	{
		// Token: 0x06000BA4 RID: 2980 RVA: 0x0003751C File Offset: 0x0003571C
		[CallerCount(30)]
		[CachedScanResults(RefRangeStart = 931075, RefRangeEnd = 931105, XrefRangeStart = 931072, XrefRangeEnd = 931075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ProfilingSampler Get<TEnum>(TEnum marker) where TEnum : Enum
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TEnum).IsValueType)
				{
					TEnum tenum = marker;
					intPtr = ((tenum is string) ? IL2CPP.ManagedStringToIl2Cpp(tenum as string) : IL2CPP.Il2CppObjectBaseToPtr(tenum as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref marker;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.MethodInfoStoreGeneric_Get_Public_Static_ProfilingSampler_TEnum_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr4) : null;
			}
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x000375B8 File Offset: 0x000357B8
		[CallerCount(78)]
		[CachedScanResults(RefRangeStart = 931124, RefRangeEnd = 931202, XrefRangeStart = 931105, XrefRangeEnd = 931124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProfilingSampler(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0003761C File Offset: 0x0003581C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 931205, RefRangeEnd = 931206, XrefRangeStart = 931202, XrefRangeEnd = 931205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Begin(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_Begin_Public_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00037678 File Offset: 0x00035878
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 931209, RefRangeEnd = 931210, XrefRangeStart = 931206, XrefRangeEnd = 931209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void End(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_End_Public_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000376D4 File Offset: 0x000358D4
		[CallerCount(0)]
		public unsafe bool IsValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_IsValid_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x00037724 File Offset: 0x00035924
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x0003777C File Offset: 0x0003597C
		public unsafe CustomSampler sampler
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_get_sampler_Internal_get_CustomSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CustomSampler>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_set_sampler_Private_set_Void_CustomSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x000377D8 File Offset: 0x000359D8
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x00037830 File Offset: 0x00035A30
		public unsafe CustomSampler inlineSampler
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_get_inlineSampler_Internal_get_CustomSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CustomSampler>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_set_inlineSampler_Private_set_Void_CustomSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x0003788C File Offset: 0x00035A8C
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x000378D8 File Offset: 0x00035AD8
		public unsafe string name
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_set_name_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000350 RID: 848
		// (set) Token: 0x06000BAF RID: 2991 RVA: 0x00037934 File Offset: 0x00035B34
		public unsafe bool enableRecording
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931210, XrefRangeEnd = 931213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_set_enableRecording_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x00037988 File Offset: 0x00035B88
		public unsafe float gpuElapsedTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931213, XrefRangeEnd = 931215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_get_gpuElapsedTime_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x000379D8 File Offset: 0x00035BD8
		public unsafe int gpuSampleCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931215, XrefRangeEnd = 931217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_get_gpuSampleCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x00037A28 File Offset: 0x00035C28
		public unsafe float cpuElapsedTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931217, XrefRangeEnd = 931219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_get_cpuElapsedTime_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x00037A78 File Offset: 0x00035C78
		public unsafe int cpuSampleCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931219, XrefRangeEnd = 931221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_get_cpuSampleCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x00037AC8 File Offset: 0x00035CC8
		public unsafe float inlineCpuElapsedTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931221, XrefRangeEnd = 931223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_get_inlineCpuElapsedTime_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x00037B18 File Offset: 0x00035D18
		public unsafe int inlineCpuSampleCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931223, XrefRangeEnd = 931225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr_get_inlineCpuSampleCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00037B68 File Offset: 0x00035D68
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProfilingSampler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSampler.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00037BB4 File Offset: 0x00035DB4
		// Note: this type is marked as 'beforefieldinit'.
		static ProfilingSampler()
		{
			Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ProfilingSampler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr);
			ProfilingSampler.NativeFieldInfoPtr_field_Private_CustomSampler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, "<sampler>k__BackingField");
			ProfilingSampler.NativeFieldInfoPtr_field_Private_CustomSampler_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, "<inlineSampler>k__BackingField");
			ProfilingSampler.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, "<name>k__BackingField");
			ProfilingSampler.NativeFieldInfoPtr_m_Recorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, "m_Recorder");
			ProfilingSampler.NativeFieldInfoPtr_m_InlineRecorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, "m_InlineRecorder");
			ProfilingSampler.NativeMethodInfoPtr_Get_Public_Static_ProfilingSampler_TEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664485);
			ProfilingSampler.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664486);
			ProfilingSampler.NativeMethodInfoPtr_Begin_Public_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664487);
			ProfilingSampler.NativeMethodInfoPtr_End_Public_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664488);
			ProfilingSampler.NativeMethodInfoPtr_IsValid_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664489);
			ProfilingSampler.NativeMethodInfoPtr_get_sampler_Internal_get_CustomSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664490);
			ProfilingSampler.NativeMethodInfoPtr_set_sampler_Private_set_Void_CustomSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664491);
			ProfilingSampler.NativeMethodInfoPtr_get_inlineSampler_Internal_get_CustomSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664492);
			ProfilingSampler.NativeMethodInfoPtr_set_inlineSampler_Private_set_Void_CustomSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664493);
			ProfilingSampler.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664494);
			ProfilingSampler.NativeMethodInfoPtr_set_name_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664495);
			ProfilingSampler.NativeMethodInfoPtr_set_enableRecording_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664496);
			ProfilingSampler.NativeMethodInfoPtr_get_gpuElapsedTime_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664497);
			ProfilingSampler.NativeMethodInfoPtr_get_gpuSampleCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664498);
			ProfilingSampler.NativeMethodInfoPtr_get_cpuElapsedTime_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664499);
			ProfilingSampler.NativeMethodInfoPtr_get_cpuSampleCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664500);
			ProfilingSampler.NativeMethodInfoPtr_get_inlineCpuElapsedTime_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664501);
			ProfilingSampler.NativeMethodInfoPtr_get_inlineCpuSampleCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664502);
			ProfilingSampler.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr, 100664503);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ProfilingSampler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x00037DC4 File Offset: 0x00035FC4
		// (set) Token: 0x06000BBA RID: 3002 RVA: 0x00037DF8 File Offset: 0x00035FF8
		public unsafe CustomSampler field_Private_CustomSampler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSampler.NativeFieldInfoPtr_field_Private_CustomSampler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSampler.NativeFieldInfoPtr_field_Private_CustomSampler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x00037E20 File Offset: 0x00036020
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x00037E54 File Offset: 0x00036054
		public unsafe CustomSampler field_Private_CustomSampler_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSampler.NativeFieldInfoPtr_field_Private_CustomSampler_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSampler.NativeFieldInfoPtr_field_Private_CustomSampler_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x00037E7C File Offset: 0x0003607C
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x00037EA5 File Offset: 0x000360A5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSampler.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSampler.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x00037ECC File Offset: 0x000360CC
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x00037F00 File Offset: 0x00036100
		public unsafe Recorder m_Recorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSampler.NativeFieldInfoPtr_m_Recorder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Recorder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSampler.NativeFieldInfoPtr_m_Recorder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x00037F28 File Offset: 0x00036128
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x00037F5C File Offset: 0x0003615C
		public unsafe Recorder m_InlineRecorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSampler.NativeFieldInfoPtr_m_InlineRecorder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Recorder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSampler.NativeFieldInfoPtr_m_InlineRecorder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000859 RID: 2137
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CustomSampler_0;

		// Token: 0x0400085A RID: 2138
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CustomSampler_1;

		// Token: 0x0400085B RID: 2139
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400085C RID: 2140
		private static readonly IntPtr NativeFieldInfoPtr_m_Recorder;

		// Token: 0x0400085D RID: 2141
		private static readonly IntPtr NativeFieldInfoPtr_m_InlineRecorder;

		// Token: 0x0400085E RID: 2142
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_ProfilingSampler_TEnum_0;

		// Token: 0x0400085F RID: 2143
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000860 RID: 2144
		private static readonly IntPtr NativeMethodInfoPtr_Begin_Public_Void_CommandBuffer_0;

		// Token: 0x04000861 RID: 2145
		private static readonly IntPtr NativeMethodInfoPtr_End_Public_Void_CommandBuffer_0;

		// Token: 0x04000862 RID: 2146
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Internal_Boolean_0;

		// Token: 0x04000863 RID: 2147
		private static readonly IntPtr NativeMethodInfoPtr_get_sampler_Internal_get_CustomSampler_0;

		// Token: 0x04000864 RID: 2148
		private static readonly IntPtr NativeMethodInfoPtr_set_sampler_Private_set_Void_CustomSampler_0;

		// Token: 0x04000865 RID: 2149
		private static readonly IntPtr NativeMethodInfoPtr_get_inlineSampler_Internal_get_CustomSampler_0;

		// Token: 0x04000866 RID: 2150
		private static readonly IntPtr NativeMethodInfoPtr_set_inlineSampler_Private_set_Void_CustomSampler_0;

		// Token: 0x04000867 RID: 2151
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

		// Token: 0x04000868 RID: 2152
		private static readonly IntPtr NativeMethodInfoPtr_set_name_Private_set_Void_String_0;

		// Token: 0x04000869 RID: 2153
		private static readonly IntPtr NativeMethodInfoPtr_set_enableRecording_Public_set_Void_Boolean_0;

		// Token: 0x0400086A RID: 2154
		private static readonly IntPtr NativeMethodInfoPtr_get_gpuElapsedTime_Public_get_Single_0;

		// Token: 0x0400086B RID: 2155
		private static readonly IntPtr NativeMethodInfoPtr_get_gpuSampleCount_Public_get_Int32_0;

		// Token: 0x0400086C RID: 2156
		private static readonly IntPtr NativeMethodInfoPtr_get_cpuElapsedTime_Public_get_Single_0;

		// Token: 0x0400086D RID: 2157
		private static readonly IntPtr NativeMethodInfoPtr_get_cpuSampleCount_Public_get_Int32_0;

		// Token: 0x0400086E RID: 2158
		private static readonly IntPtr NativeMethodInfoPtr_get_inlineCpuElapsedTime_Public_get_Single_0;

		// Token: 0x0400086F RID: 2159
		private static readonly IntPtr NativeMethodInfoPtr_get_inlineCpuSampleCount_Public_get_Int32_0;

		// Token: 0x04000870 RID: 2160
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x020000F7 RID: 247
		private sealed class MethodInfoStoreGeneric_Get_Public_Static_ProfilingSampler_TEnum_0<TEnum>
		{
			// Token: 0x04000871 RID: 2161
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ProfilingSampler.NativeMethodInfoPtr_Get_Public_Static_ProfilingSampler_TEnum_0, Il2CppClassPointerStore<ProfilingSampler>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}
	}
}
