using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000327 RID: 807
	public class GradientRemapPool : LinkedPool<GradientRemap>
	{
		// Token: 0x06002AAD RID: 10925 RVA: 0x000C84F4 File Offset: 0x000C66F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 668006, XrefRangeEnd = 668038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GradientRemapPool()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GradientRemapPool>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientRemapPool.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x000C853F File Offset: 0x000C673F
		// Note: this type is marked as 'beforefieldinit'.
		static GradientRemapPool()
		{
			Il2CppClassPointerStore<GradientRemapPool>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "GradientRemapPool");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GradientRemapPool>.NativeClassPtr);
			GradientRemapPool.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientRemapPool>.NativeClassPtr, 100668159);
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x000C8578 File Offset: 0x000C6778
		public GradientRemapPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001DCD RID: 7629
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000328 RID: 808
		[ObfuscatedName("UnityEngine.UIElements.UIR.GradientRemapPool/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique : Object
		{
			// Token: 0x06002AB0 RID: 10928 RVA: 0x000C8584 File Offset: 0x000C6784
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002AB1 RID: 10929 RVA: 0x000C85D0 File Offset: 0x000C67D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667996, XrefRangeEnd = 668002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GradientRemap __ctor_b__0_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeMethodInfoPtr___ctor_b__0_0_Internal_GradientRemap_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GradientRemap>(intPtr3) : null;
			}

			// Token: 0x06002AB2 RID: 10930 RVA: 0x000C8628 File Offset: 0x000C6828
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 668002, XrefRangeEnd = 668006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__0_1(GradientRemap gradientRemap)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(gradientRemap);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeMethodInfoPtr___ctor_b__0_1_Internal_Void_GradientRemap_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002AB3 RID: 10931 RVA: 0x000C8684 File Offset: 0x000C6884
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique()
			{
				Il2CppClassPointerStore<GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GradientRemapPool>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique>.NativeClassPtr);
				GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique>.NativeClassPtr, "<>9");
				GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeFieldInfoPtr___9__0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique>.NativeClassPtr, "<>9__0_0");
				GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeFieldInfoPtr___9__0_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique>.NativeClassPtr, "<>9__0_1");
				GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique>.NativeClassPtr, 100668161);
				GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeMethodInfoPtr___ctor_b__0_0_Internal_GradientRemap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique>.NativeClassPtr, 100668162);
				GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeMethodInfoPtr___ctor_b__0_1_Internal_Void_GradientRemap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique>.NativeClassPtr, 100668163);
			}

			// Token: 0x06002AB4 RID: 10932 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D54 RID: 3412
			// (get) Token: 0x06002AB5 RID: 10933 RVA: 0x000C8728 File Offset: 0x000C6928
			// (set) Token: 0x06002AB6 RID: 10934 RVA: 0x000C8753 File Offset: 0x000C6953
			public unsafe static GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D55 RID: 3413
			// (get) Token: 0x06002AB7 RID: 10935 RVA: 0x000C8768 File Offset: 0x000C6968
			// (set) Token: 0x06002AB8 RID: 10936 RVA: 0x000C8793 File Offset: 0x000C6993
			public unsafe static Func<GradientRemap> __9__0_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeFieldInfoPtr___9__0_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<GradientRemap>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeFieldInfoPtr___9__0_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D56 RID: 3414
			// (get) Token: 0x06002AB9 RID: 10937 RVA: 0x000C87A8 File Offset: 0x000C69A8
			// (set) Token: 0x06002ABA RID: 10938 RVA: 0x000C87D3 File Offset: 0x000C69D3
			public unsafe static Action<GradientRemap> __9__0_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeFieldInfoPtr___9__0_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GradientRemap>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GradientRemapPool.ObjectCompilerGeneratedNPrivateSealedObFu1GrAc1GrUnique.NativeFieldInfoPtr___9__0_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001DCE RID: 7630
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001DCF RID: 7631
			private static readonly IntPtr NativeFieldInfoPtr___9__0_0;

			// Token: 0x04001DD0 RID: 7632
			private static readonly IntPtr NativeFieldInfoPtr___9__0_1;

			// Token: 0x04001DD1 RID: 7633
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001DD2 RID: 7634
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_0_Internal_GradientRemap_0;

			// Token: 0x04001DD3 RID: 7635
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_1_Internal_Void_GradientRemap_0;
		}

		// Token: 0x02000329 RID: 809
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
