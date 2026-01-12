using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000142 RID: 322
	public static class ShaderUtils : Object
	{
		// Token: 0x06001270 RID: 4720 RVA: 0x00053390 File Offset: 0x00051590
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736147, RefRangeEnd = 736148, XrefRangeStart = 736134, XrefRangeEnd = 736147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetShaderPath(ShaderPathID id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtils.NativeMethodInfoPtr_GetShaderPath_Public_Static_String_ShaderPathID_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x000533E0 File Offset: 0x000515E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736148, XrefRangeEnd = 736167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ShaderPathID GetEnumFromPath(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtils.NativeMethodInfoPtr_GetEnumFromPath_Public_Static_ShaderPathID_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x00053438 File Offset: 0x00051638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736167, XrefRangeEnd = 736262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLWShader(Shader shader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtils.NativeMethodInfoPtr_IsLWShader_Public_Static_Boolean_Shader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x00053490 File Offset: 0x00051690
		// Note: this type is marked as 'beforefieldinit'.
		static ShaderUtils()
		{
			Il2CppClassPointerStore<ShaderUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ShaderUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderUtils>.NativeClassPtr);
			ShaderUtils.NativeFieldInfoPtr_s_ShaderPaths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtils>.NativeClassPtr, "s_ShaderPaths");
			ShaderUtils.NativeMethodInfoPtr_GetShaderPath_Public_Static_String_ShaderPathID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtils>.NativeClassPtr, 100665046);
			ShaderUtils.NativeMethodInfoPtr_GetEnumFromPath_Public_Static_ShaderPathID_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtils>.NativeClassPtr, 100665047);
			ShaderUtils.NativeMethodInfoPtr_IsLWShader_Public_Static_Boolean_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtils>.NativeClassPtr, 100665048);
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ShaderUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x00053510 File Offset: 0x00051710
		// (set) Token: 0x06001276 RID: 4726 RVA: 0x0005353B File Offset: 0x0005173B
		public unsafe static Il2CppStringArray s_ShaderPaths
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtils.NativeFieldInfoPtr_s_ShaderPaths, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtils.NativeFieldInfoPtr_s_ShaderPaths, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D38 RID: 3384
		private static readonly IntPtr NativeFieldInfoPtr_s_ShaderPaths;

		// Token: 0x04000D39 RID: 3385
		private static readonly IntPtr NativeMethodInfoPtr_GetShaderPath_Public_Static_String_ShaderPathID_0;

		// Token: 0x04000D3A RID: 3386
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumFromPath_Public_Static_ShaderPathID_String_0;

		// Token: 0x04000D3B RID: 3387
		private static readonly IntPtr NativeMethodInfoPtr_IsLWShader_Public_Static_Boolean_Shader_0;

		// Token: 0x02000143 RID: 323
		[ObfuscatedName("UnityEngine.Rendering.Universal.ShaderUtils/<>c__DisplayClass2_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStpaUnique : Object
		{
			// Token: 0x06001277 RID: 4727 RVA: 0x00053550 File Offset: 0x00051750
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStpaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001278 RID: 4728 RVA: 0x0005359C File Offset: 0x0005179C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetEnumFromPath_b__0(string m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique.NativeMethodInfoPtr__GetEnumFromPath_b__0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001279 RID: 4729 RVA: 0x00053604 File Offset: 0x00051804
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStpaUnique()
			{
				Il2CppClassPointerStore<ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShaderUtils>.NativeClassPtr, "<>c__DisplayClass2_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique>.NativeClassPtr);
				ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique.NativeFieldInfoPtr_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique>.NativeClassPtr, "path");
				ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique>.NativeClassPtr, 100665050);
				ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique.NativeMethodInfoPtr__GetEnumFromPath_b__0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique>.NativeClassPtr, 100665051);
			}

			// Token: 0x0600127A RID: 4730 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedStpaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000664 RID: 1636
			// (get) Token: 0x0600127B RID: 4731 RVA: 0x0005366C File Offset: 0x0005186C
			// (set) Token: 0x0600127C RID: 4732 RVA: 0x00053695 File Offset: 0x00051895
			public unsafe string path
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique.NativeFieldInfoPtr_path);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderUtils.ObjectCompilerGeneratedNPrivateSealedStpaUnique.NativeFieldInfoPtr_path), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000D3C RID: 3388
			private static readonly IntPtr NativeFieldInfoPtr_path;

			// Token: 0x04000D3D RID: 3389
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000D3E RID: 3390
			private static readonly IntPtr NativeMethodInfoPtr__GetEnumFromPath_b__0_Internal_Boolean_String_0;
		}
	}
}
