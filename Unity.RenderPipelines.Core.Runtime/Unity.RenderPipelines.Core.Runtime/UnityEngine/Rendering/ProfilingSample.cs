using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Profiling;

namespace UnityEngine.Rendering
{
	// Token: 0x020000F9 RID: 249
	public sealed class ProfilingSample : ValueType
	{
		// Token: 0x06000BC8 RID: 3016 RVA: 0x000380DC File Offset: 0x000362DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931225, XrefRangeEnd = 931232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProfilingSample(CommandBuffer cmd, string name, CustomSampler sampler = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sampler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSample.NativeMethodInfoPtr__ctor_Public_Void_CommandBuffer_String_CustomSampler_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00038174 File Offset: 0x00036374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931232, XrefRangeEnd = 931240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProfilingSample(CommandBuffer cmd, string format, Object arg)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSample.NativeMethodInfoPtr__ctor_Public_Void_CommandBuffer_String_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0003820C File Offset: 0x0003640C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931240, XrefRangeEnd = 931248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProfilingSample(CommandBuffer cmd, string format, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr));
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSample.NativeMethodInfoPtr__ctor_Public_Void_CommandBuffer_String_Il2CppReferenceArray_1_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x000382B8 File Offset: 0x000364B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931248, XrefRangeEnd = 931252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSample.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00038300 File Offset: 0x00036500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931252, XrefRangeEnd = 931256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingSample.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00038359 File Offset: 0x00036559
		public ProfilingSample(CommandBuffer cmd, string format, params Object[] args)
			: this(cmd, format, new Il2CppReferenceArray<Object>(args))
		{
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00038374 File Offset: 0x00036574
		// Note: this type is marked as 'beforefieldinit'.
		static ProfilingSample()
		{
			Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ProfilingSample");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr);
			ProfilingSample.NativeFieldInfoPtr_m_Cmd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr, "m_Cmd");
			ProfilingSample.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr, "m_Name");
			ProfilingSample.NativeFieldInfoPtr_m_Disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr, "m_Disposed");
			ProfilingSample.NativeFieldInfoPtr_m_Sampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr, "m_Sampler");
			ProfilingSample.NativeMethodInfoPtr__ctor_Public_Void_CommandBuffer_String_CustomSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr, 100664506);
			ProfilingSample.NativeMethodInfoPtr__ctor_Public_Void_CommandBuffer_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr, 100664507);
			ProfilingSample.NativeMethodInfoPtr__ctor_Public_Void_CommandBuffer_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr, 100664508);
			ProfilingSample.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr, 100664509);
			ProfilingSample.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr, 100664510);
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0000415B File Offset: 0x0000235B
		public ProfilingSample(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00038458 File Offset: 0x00036658
		public ProfilingSample()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProfilingSample>.NativeClassPtr))
		{
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x0003846C File Offset: 0x0003666C
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x000384A0 File Offset: 0x000366A0
		public unsafe CommandBuffer m_Cmd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSample.NativeFieldInfoPtr_m_Cmd);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommandBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSample.NativeFieldInfoPtr_m_Cmd), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x000384C8 File Offset: 0x000366C8
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x000384F1 File Offset: 0x000366F1
		public unsafe string m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSample.NativeFieldInfoPtr_m_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSample.NativeFieldInfoPtr_m_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x00038518 File Offset: 0x00036718
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x00038540 File Offset: 0x00036740
		public unsafe bool m_Disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSample.NativeFieldInfoPtr_m_Disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSample.NativeFieldInfoPtr_m_Disposed)) = value;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00038564 File Offset: 0x00036764
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x00038598 File Offset: 0x00036798
		public unsafe CustomSampler m_Sampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSample.NativeFieldInfoPtr_m_Sampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfilingSample.NativeFieldInfoPtr_m_Sampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000874 RID: 2164
		private static readonly IntPtr NativeFieldInfoPtr_m_Cmd;

		// Token: 0x04000875 RID: 2165
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04000876 RID: 2166
		private static readonly IntPtr NativeFieldInfoPtr_m_Disposed;

		// Token: 0x04000877 RID: 2167
		private static readonly IntPtr NativeFieldInfoPtr_m_Sampler;

		// Token: 0x04000878 RID: 2168
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CommandBuffer_String_CustomSampler_0;

		// Token: 0x04000879 RID: 2169
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CommandBuffer_String_Object_0;

		// Token: 0x0400087A RID: 2170
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CommandBuffer_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400087B RID: 2171
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400087C RID: 2172
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0;
	}
}
