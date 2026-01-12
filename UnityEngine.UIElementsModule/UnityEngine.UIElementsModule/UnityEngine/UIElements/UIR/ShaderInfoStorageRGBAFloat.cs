using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000319 RID: 793
	public class ShaderInfoStorageRGBAFloat : ShaderInfoStorage<Color>
	{
		// Token: 0x06002A05 RID: 10757 RVA: 0x000C5068 File Offset: 0x000C3268
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667035, RefRangeEnd = 667036, XrefRangeStart = 667028, XrefRangeEnd = 667035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShaderInfoStorageRGBAFloat(int initialSize = 64, int maxSize = 4096)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShaderInfoStorageRGBAFloat>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderInfoStorageRGBAFloat.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x000C50D8 File Offset: 0x000C32D8
		// Note: this type is marked as 'beforefieldinit'.
		static ShaderInfoStorageRGBAFloat()
		{
			Il2CppClassPointerStore<ShaderInfoStorageRGBAFloat>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "ShaderInfoStorageRGBAFloat");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderInfoStorageRGBAFloat>.NativeClassPtr);
			ShaderInfoStorageRGBAFloat.NativeFieldInfoPtr_s_Convert = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInfoStorageRGBAFloat>.NativeClassPtr, "s_Convert");
			ShaderInfoStorageRGBAFloat.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorageRGBAFloat>.NativeClassPtr, 100668095);
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x000C5130 File Offset: 0x000C3330
		public ShaderInfoStorageRGBAFloat(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06002A08 RID: 10760 RVA: 0x000C513C File Offset: 0x000C333C
		// (set) Token: 0x06002A09 RID: 10761 RVA: 0x000C5167 File Offset: 0x000C3367
		public unsafe static Func<Color, Color> s_Convert
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderInfoStorageRGBAFloat.NativeFieldInfoPtr_s_Convert, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Color, Color>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderInfoStorageRGBAFloat.NativeFieldInfoPtr_s_Convert, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001D56 RID: 7510
		private static readonly IntPtr NativeFieldInfoPtr_s_Convert;

		// Token: 0x04001D57 RID: 7511
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x0200031A RID: 794
		[ObfuscatedName("UnityEngine.UIElements.UIR.ShaderInfoStorageRGBAFloat/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x06002A0A RID: 10762 RVA: 0x000C517C File Offset: 0x000C337C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002A0B RID: 10763 RVA: 0x000C51C8 File Offset: 0x000C33C8
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 667024, RefRangeEnd = 667028, XrefRangeStart = 667024, XrefRangeEnd = 667024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Color __cctor_b__2_0(Color c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref c;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__2_0_Internal_Color_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002A0C RID: 10764 RVA: 0x000C522C File Offset: 0x000C342C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShaderInfoStorageRGBAFloat>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100668098);
				ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__2_0_Internal_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100668099);
			}

			// Token: 0x06002A0D RID: 10765 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D27 RID: 3367
			// (get) Token: 0x06002A0E RID: 10766 RVA: 0x000C5294 File Offset: 0x000C3494
			// (set) Token: 0x06002A0F RID: 10767 RVA: 0x000C52BF File Offset: 0x000C34BF
			public unsafe static ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShaderInfoStorageRGBAFloat.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001D58 RID: 7512
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001D59 RID: 7513
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001D5A RID: 7514
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__2_0_Internal_Color_Color_0;
		}

		// Token: 0x0200031B RID: 795
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
