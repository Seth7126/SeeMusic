using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000316 RID: 790
	public class ShaderInfoStorageRGBA32 : ShaderInfoStorage<Color32>
	{
		// Token: 0x060029FA RID: 10746 RVA: 0x000C4DFC File Offset: 0x000C2FFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667023, RefRangeEnd = 667024, XrefRangeStart = 667016, XrefRangeEnd = 667023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShaderInfoStorageRGBA32(int initialSize = 64, int maxSize = 4096)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShaderInfoStorageRGBA32>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderInfoStorageRGBA32.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x000C4E6C File Offset: 0x000C306C
		// Note: this type is marked as 'beforefieldinit'.
		static ShaderInfoStorageRGBA32()
		{
			Il2CppClassPointerStore<ShaderInfoStorageRGBA32>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "ShaderInfoStorageRGBA32");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderInfoStorageRGBA32>.NativeClassPtr);
			ShaderInfoStorageRGBA32.NativeFieldInfoPtr_s_Convert = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInfoStorageRGBA32>.NativeClassPtr, "s_Convert");
			ShaderInfoStorageRGBA32.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorageRGBA32>.NativeClassPtr, 100668090);
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x000C4EC4 File Offset: 0x000C30C4
		public ShaderInfoStorageRGBA32(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x060029FD RID: 10749 RVA: 0x000C4ED0 File Offset: 0x000C30D0
		// (set) Token: 0x060029FE RID: 10750 RVA: 0x000C4EFB File Offset: 0x000C30FB
		public unsafe static Func<Color, Color32> s_Convert
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderInfoStorageRGBA32.NativeFieldInfoPtr_s_Convert, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Color, Color32>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderInfoStorageRGBA32.NativeFieldInfoPtr_s_Convert, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001D51 RID: 7505
		private static readonly IntPtr NativeFieldInfoPtr_s_Convert;

		// Token: 0x04001D52 RID: 7506
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x02000317 RID: 791
		[ObfuscatedName("UnityEngine.UIElements.UIR.ShaderInfoStorageRGBA32/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x060029FF RID: 10751 RVA: 0x000C4F10 File Offset: 0x000C3110
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002A00 RID: 10752 RVA: 0x000C4F5C File Offset: 0x000C315C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667015, XrefRangeEnd = 667016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Color32 __cctor_b__2_0(Color c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref c;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__2_0_Internal_Color32_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002A01 RID: 10753 RVA: 0x000C4FC0 File Offset: 0x000C31C0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShaderInfoStorageRGBA32>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100668093);
				ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__2_0_Internal_Color32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100668094);
			}

			// Token: 0x06002A02 RID: 10754 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D25 RID: 3365
			// (get) Token: 0x06002A03 RID: 10755 RVA: 0x000C5028 File Offset: 0x000C3228
			// (set) Token: 0x06002A04 RID: 10756 RVA: 0x000C5053 File Offset: 0x000C3253
			public unsafe static ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShaderInfoStorageRGBA32.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001D53 RID: 7507
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001D54 RID: 7508
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001D55 RID: 7509
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__2_0_Internal_Color32_Color_0;
		}

		// Token: 0x02000318 RID: 792
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
