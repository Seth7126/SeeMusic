using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace MakeIt.Core
{
	// Token: 0x0200001C RID: 28
	public class RenderTargetFileSaver : MonoBehaviour
	{
		// Token: 0x06000091 RID: 145 RVA: 0x0000494C File Offset: 0x00002B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180398, XrefRangeEnd = 1180402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetFileSaver.NativeMethodInfoPtr_Start_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004990 File Offset: 0x00002B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180402, XrefRangeEnd = 1180420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPostRender()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetFileSaver.NativeMethodInfoPtr_OnPostRender_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000049D4 File Offset: 0x00002BD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180420, XrefRangeEnd = 1180425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTargetFileSaver()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderTargetFileSaver>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetFileSaver.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004A20 File Offset: 0x00002C20
		// Note: this type is marked as 'beforefieldinit'.
		static RenderTargetFileSaver()
		{
			Il2CppClassPointerStore<RenderTargetFileSaver>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Core.dll", "MakeIt.Core", "RenderTargetFileSaver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderTargetFileSaver>.NativeClassPtr);
			RenderTargetFileSaver.NativeFieldInfoPtr_filename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetFileSaver>.NativeClassPtr, "filename");
			RenderTargetFileSaver.NativeFieldInfoPtr__camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetFileSaver>.NativeClassPtr, "_camera");
			RenderTargetFileSaver.NativeMethodInfoPtr_Start_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetFileSaver>.NativeClassPtr, 100663353);
			RenderTargetFileSaver.NativeMethodInfoPtr_OnPostRender_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetFileSaver>.NativeClassPtr, 100663354);
			RenderTargetFileSaver.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetFileSaver>.NativeClassPtr, 100663355);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004AB4 File Offset: 0x00002CB4
		public RenderTargetFileSaver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00004AC0 File Offset: 0x00002CC0
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00004AE9 File Offset: 0x00002CE9
		public unsafe string filename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetFileSaver.NativeFieldInfoPtr_filename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetFileSaver.NativeFieldInfoPtr_filename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00004B10 File Offset: 0x00002D10
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00004B44 File Offset: 0x00002D44
		public unsafe Camera _camera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetFileSaver.NativeFieldInfoPtr__camera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetFileSaver.NativeFieldInfoPtr__camera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeFieldInfoPtr_filename;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeFieldInfoPtr__camera;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_Start_Protected_Void_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_OnPostRender_Protected_Void_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
