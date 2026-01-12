using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Events;

namespace UnityEngine
{
	// Token: 0x020001C1 RID: 449
	public static class BeforeRenderHelper : Object
	{
		// Token: 0x060008C5 RID: 2245 RVA: 0x0001C898 File Offset: 0x0001AA98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 761334, RefRangeEnd = 761335, XrefRangeStart = 761316, XrefRangeEnd = 761334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Invoke()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BeforeRenderHelper.NativeMethodInfoPtr_Invoke_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0001C8CC File Offset: 0x0001AACC
		// Note: this type is marked as 'beforefieldinit'.
		static BeforeRenderHelper()
		{
			Il2CppClassPointerStore<BeforeRenderHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "BeforeRenderHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BeforeRenderHelper>.NativeClassPtr);
			BeforeRenderHelper.NativeFieldInfoPtr_s_OrderBlocks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BeforeRenderHelper>.NativeClassPtr, "s_OrderBlocks");
			BeforeRenderHelper.NativeMethodInfoPtr_Invoke_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BeforeRenderHelper>.NativeClassPtr, 100663930);
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x000039F2 File Offset: 0x00001BF2
		public BeforeRenderHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x0001C924 File Offset: 0x0001AB24
		// (set) Token: 0x060008C9 RID: 2249 RVA: 0x0001C94F File Offset: 0x0001AB4F
		public unsafe static List<BeforeRenderHelper.OrderBlock> s_OrderBlocks
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BeforeRenderHelper.NativeFieldInfoPtr_s_OrderBlocks, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<BeforeRenderHelper.OrderBlock>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BeforeRenderHelper.NativeFieldInfoPtr_s_OrderBlocks, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0001C964 File Offset: 0x0001AB64
		public static int GetUpdateOrder(UnityEngine.Events.UnityAction callback)
		{
			Il2CppReferenceArray<Object> customAttributes = callback.Method.GetCustomAttributes(Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<BeforeRenderOrderAttribute>()), true);
			BeforeRenderOrderAttribute beforeRenderOrderAttribute = ((customAttributes != null && customAttributes.Length != 0) ? customAttributes[0].TryCast<BeforeRenderOrderAttribute>() : null);
			return (beforeRenderOrderAttribute != null) ? beforeRenderOrderAttribute.order : 0;
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void RegisterCallback(UnityEngine.Events.UnityAction callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void UnregisterCallback(UnityEngine.Events.UnityAction callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000599 RID: 1433
		private static readonly IntPtr NativeFieldInfoPtr_s_OrderBlocks;

		// Token: 0x0400059A RID: 1434
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Static_Void_0;

		// Token: 0x020001C2 RID: 450
		public sealed class OrderBlock : ValueType
		{
			// Token: 0x060008CD RID: 2253 RVA: 0x0001C9AC File Offset: 0x0001ABAC
			// Note: this type is marked as 'beforefieldinit'.
			static OrderBlock()
			{
				Il2CppClassPointerStore<BeforeRenderHelper.OrderBlock>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BeforeRenderHelper>.NativeClassPtr, "OrderBlock");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BeforeRenderHelper.OrderBlock>.NativeClassPtr);
				BeforeRenderHelper.OrderBlock.NativeFieldInfoPtr_order = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BeforeRenderHelper.OrderBlock>.NativeClassPtr, "order");
				BeforeRenderHelper.OrderBlock.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BeforeRenderHelper.OrderBlock>.NativeClassPtr, "callback");
			}

			// Token: 0x060008CE RID: 2254 RVA: 0x00004B12 File Offset: 0x00002D12
			public OrderBlock(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060008CF RID: 2255 RVA: 0x0001C9FF File Offset: 0x0001ABFF
			public OrderBlock()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BeforeRenderHelper.OrderBlock>.NativeClassPtr))
			{
			}

			// Token: 0x1700017D RID: 381
			// (get) Token: 0x060008D0 RID: 2256 RVA: 0x0001CA14 File Offset: 0x0001AC14
			// (set) Token: 0x060008D1 RID: 2257 RVA: 0x0001CA3C File Offset: 0x0001AC3C
			public unsafe int order
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BeforeRenderHelper.OrderBlock.NativeFieldInfoPtr_order);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BeforeRenderHelper.OrderBlock.NativeFieldInfoPtr_order)) = value;
				}
			}

			// Token: 0x1700017E RID: 382
			// (get) Token: 0x060008D2 RID: 2258 RVA: 0x0001CA60 File Offset: 0x0001AC60
			// (set) Token: 0x060008D3 RID: 2259 RVA: 0x0001CA94 File Offset: 0x0001AC94
			public unsafe UnityEngine.Events.UnityAction callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BeforeRenderHelper.OrderBlock.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.Events.UnityAction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BeforeRenderHelper.OrderBlock.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400059B RID: 1435
			private static readonly IntPtr NativeFieldInfoPtr_order;

			// Token: 0x0400059C RID: 1436
			private static readonly IntPtr NativeFieldInfoPtr_callback;
		}
	}
}
