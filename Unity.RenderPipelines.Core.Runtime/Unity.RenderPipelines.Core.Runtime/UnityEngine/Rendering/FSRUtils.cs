using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200014E RID: 334
	public static class FSRUtils : Object
	{
		// Token: 0x06001081 RID: 4225 RVA: 0x00051588 File Offset: 0x0004F788
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 936934, RefRangeEnd = 936935, XrefRangeStart = 936923, XrefRangeEnd = 936934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetEasuConstants(CommandBuffer cmd, Vector2 inputViewportSizeInPixels, Vector2 inputImageSizeInPixels, Vector2 outputImageSizeInPixels)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputViewportSizeInPixels;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputImageSizeInPixels;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outputImageSizeInPixels;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSRUtils.NativeMethodInfoPtr_SetEasuConstants_Public_Static_Void_CommandBuffer_Vector2_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x0005160C File Offset: 0x0004F80C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936935, XrefRangeEnd = 936945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRcasConstants(CommandBuffer cmd, float sharpnessStops = 0.2f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sharpnessStops;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSRUtils.NativeMethodInfoPtr_SetRcasConstants_Public_Static_Void_CommandBuffer_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x0005166C File Offset: 0x0004F86C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 936955, RefRangeEnd = 936956, XrefRangeStart = 936945, XrefRangeEnd = 936955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRcasConstantsLinear(CommandBuffer cmd, float sharpnessLinear = 0.92f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sharpnessLinear;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSRUtils.NativeMethodInfoPtr_SetRcasConstantsLinear_Public_Static_Void_CommandBuffer_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x000516CC File Offset: 0x0004F8CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 936957, RefRangeEnd = 936959, XrefRangeStart = 936956, XrefRangeEnd = 936957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSupported()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSRUtils.NativeMethodInfoPtr_IsSupported_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x00051710 File Offset: 0x0004F910
		// Note: this type is marked as 'beforefieldinit'.
		static FSRUtils()
		{
			Il2CppClassPointerStore<FSRUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "FSRUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FSRUtils>.NativeClassPtr);
			FSRUtils.NativeFieldInfoPtr_kMaxSharpnessStops = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSRUtils>.NativeClassPtr, "kMaxSharpnessStops");
			FSRUtils.NativeFieldInfoPtr_kDefaultSharpnessStops = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSRUtils>.NativeClassPtr, "kDefaultSharpnessStops");
			FSRUtils.NativeFieldInfoPtr_kDefaultSharpnessLinear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSRUtils>.NativeClassPtr, "kDefaultSharpnessLinear");
			FSRUtils.NativeMethodInfoPtr_SetEasuConstants_Public_Static_Void_CommandBuffer_Vector2_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSRUtils>.NativeClassPtr, 100665080);
			FSRUtils.NativeMethodInfoPtr_SetRcasConstants_Public_Static_Void_CommandBuffer_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSRUtils>.NativeClassPtr, 100665081);
			FSRUtils.NativeMethodInfoPtr_SetRcasConstantsLinear_Public_Static_Void_CommandBuffer_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSRUtils>.NativeClassPtr, 100665082);
			FSRUtils.NativeMethodInfoPtr_IsSupported_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSRUtils>.NativeClassPtr, 100665083);
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public FSRUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x000517CC File Offset: 0x0004F9CC
		// (set) Token: 0x06001088 RID: 4232 RVA: 0x000517EA File Offset: 0x0004F9EA
		public unsafe static float kMaxSharpnessStops
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(FSRUtils.NativeFieldInfoPtr_kMaxSharpnessStops, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FSRUtils.NativeFieldInfoPtr_kMaxSharpnessStops, (void*)(&value));
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x000517FC File Offset: 0x0004F9FC
		// (set) Token: 0x0600108A RID: 4234 RVA: 0x0005181A File Offset: 0x0004FA1A
		public unsafe static float kDefaultSharpnessStops
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(FSRUtils.NativeFieldInfoPtr_kDefaultSharpnessStops, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FSRUtils.NativeFieldInfoPtr_kDefaultSharpnessStops, (void*)(&value));
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x0005182C File Offset: 0x0004FA2C
		// (set) Token: 0x0600108C RID: 4236 RVA: 0x0005184A File Offset: 0x0004FA4A
		public unsafe static float kDefaultSharpnessLinear
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(FSRUtils.NativeFieldInfoPtr_kDefaultSharpnessLinear, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FSRUtils.NativeFieldInfoPtr_kDefaultSharpnessLinear, (void*)(&value));
			}
		}

		// Token: 0x04000C3E RID: 3134
		private static readonly IntPtr NativeFieldInfoPtr_kMaxSharpnessStops;

		// Token: 0x04000C3F RID: 3135
		private static readonly IntPtr NativeFieldInfoPtr_kDefaultSharpnessStops;

		// Token: 0x04000C40 RID: 3136
		private static readonly IntPtr NativeFieldInfoPtr_kDefaultSharpnessLinear;

		// Token: 0x04000C41 RID: 3137
		private static readonly IntPtr NativeMethodInfoPtr_SetEasuConstants_Public_Static_Void_CommandBuffer_Vector2_Vector2_Vector2_0;

		// Token: 0x04000C42 RID: 3138
		private static readonly IntPtr NativeMethodInfoPtr_SetRcasConstants_Public_Static_Void_CommandBuffer_Single_0;

		// Token: 0x04000C43 RID: 3139
		private static readonly IntPtr NativeMethodInfoPtr_SetRcasConstantsLinear_Public_Static_Void_CommandBuffer_Single_0;

		// Token: 0x04000C44 RID: 3140
		private static readonly IntPtr NativeMethodInfoPtr_IsSupported_Public_Static_Boolean_0;

		// Token: 0x0200014F RID: 335
		public static class ShaderConstants : Object
		{
			// Token: 0x0600108D RID: 4237 RVA: 0x0005185C File Offset: 0x0004FA5C
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderConstants()
			{
				Il2CppClassPointerStore<FSRUtils.ShaderConstants>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FSRUtils>.NativeClassPtr, "ShaderConstants");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FSRUtils.ShaderConstants>.NativeClassPtr);
				FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrEasuConstants0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSRUtils.ShaderConstants>.NativeClassPtr, "_FsrEasuConstants0");
				FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrEasuConstants1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSRUtils.ShaderConstants>.NativeClassPtr, "_FsrEasuConstants1");
				FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrEasuConstants2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSRUtils.ShaderConstants>.NativeClassPtr, "_FsrEasuConstants2");
				FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrEasuConstants3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSRUtils.ShaderConstants>.NativeClassPtr, "_FsrEasuConstants3");
				FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrRcasConstants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSRUtils.ShaderConstants>.NativeClassPtr, "_FsrRcasConstants");
			}

			// Token: 0x0600108E RID: 4238 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ShaderConstants(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004A8 RID: 1192
			// (get) Token: 0x0600108F RID: 4239 RVA: 0x000518EC File Offset: 0x0004FAEC
			// (set) Token: 0x06001090 RID: 4240 RVA: 0x0005190A File Offset: 0x0004FB0A
			public unsafe static int _FsrEasuConstants0
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrEasuConstants0, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrEasuConstants0, (void*)(&value));
				}
			}

			// Token: 0x170004A9 RID: 1193
			// (get) Token: 0x06001091 RID: 4241 RVA: 0x0005191C File Offset: 0x0004FB1C
			// (set) Token: 0x06001092 RID: 4242 RVA: 0x0005193A File Offset: 0x0004FB3A
			public unsafe static int _FsrEasuConstants1
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrEasuConstants1, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrEasuConstants1, (void*)(&value));
				}
			}

			// Token: 0x170004AA RID: 1194
			// (get) Token: 0x06001093 RID: 4243 RVA: 0x0005194C File Offset: 0x0004FB4C
			// (set) Token: 0x06001094 RID: 4244 RVA: 0x0005196A File Offset: 0x0004FB6A
			public unsafe static int _FsrEasuConstants2
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrEasuConstants2, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrEasuConstants2, (void*)(&value));
				}
			}

			// Token: 0x170004AB RID: 1195
			// (get) Token: 0x06001095 RID: 4245 RVA: 0x0005197C File Offset: 0x0004FB7C
			// (set) Token: 0x06001096 RID: 4246 RVA: 0x0005199A File Offset: 0x0004FB9A
			public unsafe static int _FsrEasuConstants3
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrEasuConstants3, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrEasuConstants3, (void*)(&value));
				}
			}

			// Token: 0x170004AC RID: 1196
			// (get) Token: 0x06001097 RID: 4247 RVA: 0x000519AC File Offset: 0x0004FBAC
			// (set) Token: 0x06001098 RID: 4248 RVA: 0x000519CA File Offset: 0x0004FBCA
			public unsafe static int _FsrRcasConstants
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrRcasConstants, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FSRUtils.ShaderConstants.NativeFieldInfoPtr__FsrRcasConstants, (void*)(&value));
				}
			}

			// Token: 0x04000C45 RID: 3141
			private static readonly IntPtr NativeFieldInfoPtr__FsrEasuConstants0;

			// Token: 0x04000C46 RID: 3142
			private static readonly IntPtr NativeFieldInfoPtr__FsrEasuConstants1;

			// Token: 0x04000C47 RID: 3143
			private static readonly IntPtr NativeFieldInfoPtr__FsrEasuConstants2;

			// Token: 0x04000C48 RID: 3144
			private static readonly IntPtr NativeFieldInfoPtr__FsrEasuConstants3;

			// Token: 0x04000C49 RID: 3145
			private static readonly IntPtr NativeFieldInfoPtr__FsrRcasConstants;
		}
	}
}
