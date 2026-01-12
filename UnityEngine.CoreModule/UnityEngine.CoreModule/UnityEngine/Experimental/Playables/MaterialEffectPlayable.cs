using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Experimental.Playables
{
	// Token: 0x020009A6 RID: 2470
	[StructLayout(2)]
	public struct MaterialEffectPlayable
	{
		// Token: 0x06003468 RID: 13416 RVA: 0x000AB318 File Offset: 0x000A9518
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.Playables.PlayableHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialEffectPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x000AB35C File Offset: 0x000A955C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846725, XrefRangeEnd = 846732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(MaterialEffectPlayable other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialEffectPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_MaterialEffectPlayable_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x000AB3B0 File Offset: 0x000A95B0
		// Note: this type is marked as 'beforefieldinit'.
		static MaterialEffectPlayable()
		{
			Il2CppClassPointerStore<MaterialEffectPlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Experimental.Playables", "MaterialEffectPlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaterialEffectPlayable>.NativeClassPtr);
			MaterialEffectPlayable.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialEffectPlayable>.NativeClassPtr, "m_Handle");
			MaterialEffectPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialEffectPlayable>.NativeClassPtr, 100667223);
			MaterialEffectPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_MaterialEffectPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialEffectPlayable>.NativeClassPtr, 100667224);
			MaterialEffectPlayable.GetMaterialInternalDelegateField = IL2CPP.ResolveICall<MaterialEffectPlayable.GetMaterialInternalDelegate>("UnityEngine.Experimental.Playables.MaterialEffectPlayable::GetMaterialInternal");
			MaterialEffectPlayable.SetMaterialInternalDelegateField = IL2CPP.ResolveICall<MaterialEffectPlayable.SetMaterialInternalDelegate>("UnityEngine.Experimental.Playables.MaterialEffectPlayable::SetMaterialInternal");
			MaterialEffectPlayable.GetPassInternalDelegateField = IL2CPP.ResolveICall<MaterialEffectPlayable.GetPassInternalDelegate>("UnityEngine.Experimental.Playables.MaterialEffectPlayable::GetPassInternal");
			MaterialEffectPlayable.SetPassInternalDelegateField = IL2CPP.ResolveICall<MaterialEffectPlayable.SetPassInternalDelegate>("UnityEngine.Experimental.Playables.MaterialEffectPlayable::SetPassInternal");
			MaterialEffectPlayable.InternalCreateMaterialEffectPlayableDelegateField = IL2CPP.ResolveICall<MaterialEffectPlayable.InternalCreateMaterialEffectPlayableDelegate>("UnityEngine.Experimental.Playables.MaterialEffectPlayable::InternalCreateMaterialEffectPlayable");
			MaterialEffectPlayable.ValidateTypeDelegateField = IL2CPP.ResolveICall<MaterialEffectPlayable.ValidateTypeDelegate>("UnityEngine.Experimental.Playables.MaterialEffectPlayable::ValidateType");
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x000AB476 File Offset: 0x000A9676
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MaterialEffectPlayable>.NativeClassPtr, ref this));
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x000AB488 File Offset: 0x000A9688
		public static MaterialEffectPlayable Create(UnityEngine.Playables.PlayableGraph graph, Material material, [Optional] int pass)
		{
			UnityEngine.Playables.PlayableHandle playableHandle = MaterialEffectPlayable.CreateHandle(graph, material, pass);
			return new MaterialEffectPlayable(playableHandle);
		}

		// Token: 0x0600346D RID: 13421 RVA: 0x000AB4AC File Offset: 0x000A96AC
		public static UnityEngine.Playables.PlayableHandle CreateHandle(UnityEngine.Playables.PlayableGraph graph, Material material, int pass)
		{
			UnityEngine.Playables.PlayableHandle @null = UnityEngine.Playables.PlayableHandle.Null;
			bool flag = !MaterialEffectPlayable.InternalCreateMaterialEffectPlayable(ref graph, material, pass, ref @null);
			UnityEngine.Playables.PlayableHandle playableHandle;
			if (flag)
			{
				playableHandle = UnityEngine.Playables.PlayableHandle.Null;
			}
			else
			{
				playableHandle = @null;
			}
			return playableHandle;
		}

		// Token: 0x0600346E RID: 13422 RVA: 0x000AB4E0 File Offset: 0x000A96E0
		public static implicit operator UnityEngine.Playables.Playable(MaterialEffectPlayable playable)
		{
			return new UnityEngine.Playables.Playable(playable.GetHandle());
		}

		// Token: 0x0600346F RID: 13423 RVA: 0x000AB500 File Offset: 0x000A9700
		public static explicit operator MaterialEffectPlayable(UnityEngine.Playables.Playable playable)
		{
			return new MaterialEffectPlayable(playable.GetHandle());
		}

		// Token: 0x06003470 RID: 13424 RVA: 0x000AB520 File Offset: 0x000A9720
		public Material GetMaterial()
		{
			return MaterialEffectPlayable.GetMaterialInternal(ref this.m_Handle);
		}

		// Token: 0x06003471 RID: 13425 RVA: 0x000AB53D File Offset: 0x000A973D
		public void SetMaterial(Material value)
		{
			MaterialEffectPlayable.SetMaterialInternal(ref this.m_Handle, value);
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x000AB550 File Offset: 0x000A9750
		public int GetPass()
		{
			return MaterialEffectPlayable.GetPassInternal(ref this.m_Handle);
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x000AB56D File Offset: 0x000A976D
		public void SetPass(int value)
		{
			MaterialEffectPlayable.SetPassInternal(ref this.m_Handle, value);
		}

		// Token: 0x06003474 RID: 13428 RVA: 0x000AB580 File Offset: 0x000A9780
		public static Material GetMaterialInternal(ref UnityEngine.Playables.PlayableHandle hdl)
		{
			IntPtr intPtr = MaterialEffectPlayable.GetMaterialInternalDelegateField(ref hdl);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}

		// Token: 0x06003475 RID: 13429 RVA: 0x000AB5B3 File Offset: 0x000A97B3
		public static void SetMaterialInternal(ref UnityEngine.Playables.PlayableHandle hdl, Material material)
		{
			MaterialEffectPlayable.SetMaterialInternalDelegateField(ref hdl, IL2CPP.Il2CppObjectBaseToPtr(material));
		}

		// Token: 0x06003476 RID: 13430 RVA: 0x000AB5CC File Offset: 0x000A97CC
		public static int GetPassInternal(ref UnityEngine.Playables.PlayableHandle hdl)
		{
			return MaterialEffectPlayable.GetPassInternalDelegateField(ref hdl);
		}

		// Token: 0x06003477 RID: 13431 RVA: 0x000AB5DC File Offset: 0x000A97DC
		public static void SetPassInternal(ref UnityEngine.Playables.PlayableHandle hdl, int pass)
		{
			MaterialEffectPlayable.SetPassInternalDelegateField(ref hdl, pass);
		}

		// Token: 0x06003478 RID: 13432 RVA: 0x000AB5F0 File Offset: 0x000A97F0
		public static bool InternalCreateMaterialEffectPlayable(ref UnityEngine.Playables.PlayableGraph graph, Material material, int pass, ref UnityEngine.Playables.PlayableHandle handle)
		{
			return MaterialEffectPlayable.InternalCreateMaterialEffectPlayableDelegateField(ref graph, IL2CPP.Il2CppObjectBaseToPtr(material), pass, ref handle);
		}

		// Token: 0x06003479 RID: 13433 RVA: 0x000AB611 File Offset: 0x000A9811
		public static bool ValidateType(ref UnityEngine.Playables.PlayableHandle hdl)
		{
			return MaterialEffectPlayable.ValidateTypeDelegateField(ref hdl);
		}

		// Token: 0x04002201 RID: 8705
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04002202 RID: 8706
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x04002203 RID: 8707
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_MaterialEffectPlayable_0;

		// Token: 0x04002204 RID: 8708
		[FieldOffset(0)]
		public UnityEngine.Playables.PlayableHandle m_Handle;

		// Token: 0x04002205 RID: 8709
		private static readonly MaterialEffectPlayable.GetMaterialInternalDelegate GetMaterialInternalDelegateField;

		// Token: 0x04002206 RID: 8710
		private static readonly MaterialEffectPlayable.SetMaterialInternalDelegate SetMaterialInternalDelegateField;

		// Token: 0x04002207 RID: 8711
		private static readonly MaterialEffectPlayable.GetPassInternalDelegate GetPassInternalDelegateField;

		// Token: 0x04002208 RID: 8712
		private static readonly MaterialEffectPlayable.SetPassInternalDelegate SetPassInternalDelegateField;

		// Token: 0x04002209 RID: 8713
		private static readonly MaterialEffectPlayable.InternalCreateMaterialEffectPlayableDelegate InternalCreateMaterialEffectPlayableDelegateField;

		// Token: 0x0400220A RID: 8714
		private static readonly MaterialEffectPlayable.ValidateTypeDelegate ValidateTypeDelegateField;

		// Token: 0x020009A7 RID: 2471
		// (Invoke) Token: 0x0600347B RID: 13435
		private delegate IntPtr GetMaterialInternalDelegate(IntPtr hdl);

		// Token: 0x020009A8 RID: 2472
		// (Invoke) Token: 0x0600347D RID: 13437
		private delegate void SetMaterialInternalDelegate(IntPtr hdl, IntPtr material);

		// Token: 0x020009A9 RID: 2473
		// (Invoke) Token: 0x0600347F RID: 13439
		private delegate int GetPassInternalDelegate(IntPtr hdl);

		// Token: 0x020009AA RID: 2474
		// (Invoke) Token: 0x06003481 RID: 13441
		private delegate void SetPassInternalDelegate(IntPtr hdl, int pass);

		// Token: 0x020009AB RID: 2475
		// (Invoke) Token: 0x06003483 RID: 13443
		private delegate bool InternalCreateMaterialEffectPlayableDelegate(IntPtr graph, IntPtr material, int pass, IntPtr handle);

		// Token: 0x020009AC RID: 2476
		// (Invoke) Token: 0x06003485 RID: 13445
		private delegate bool ValidateTypeDelegate(IntPtr hdl);
	}
}
