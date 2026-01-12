using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	// Token: 0x0200019F RID: 415
	public sealed class ContourVertex : ValueType
	{
		// Token: 0x06001983 RID: 6531 RVA: 0x0006FF24 File Offset: 0x0006E124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741426, XrefRangeEnd = 741432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContourVertex.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x0006FF74 File Offset: 0x0006E174
		// Note: this type is marked as 'beforefieldinit'.
		static ContourVertex()
		{
			Il2CppClassPointerStore<ContourVertex>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.LibTessDotNet", "ContourVertex");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContourVertex>.NativeClassPtr);
			ContourVertex.NativeFieldInfoPtr_Position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContourVertex>.NativeClassPtr, "Position");
			ContourVertex.NativeFieldInfoPtr_Data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContourVertex>.NativeClassPtr, "Data");
			ContourVertex.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContourVertex>.NativeClassPtr, 100665562);
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x0001105C File Offset: 0x0000F25C
		public ContourVertex(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x0006FFE0 File Offset: 0x0006E1E0
		public ContourVertex()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContourVertex>.NativeClassPtr))
		{
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06001987 RID: 6535 RVA: 0x0006FFF4 File Offset: 0x0006E1F4
		// (set) Token: 0x06001988 RID: 6536 RVA: 0x0007001C File Offset: 0x0006E21C
		public unsafe Vec3 Position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContourVertex.NativeFieldInfoPtr_Position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContourVertex.NativeFieldInfoPtr_Position)) = value;
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06001989 RID: 6537 RVA: 0x00070040 File Offset: 0x0006E240
		// (set) Token: 0x0600198A RID: 6538 RVA: 0x00070074 File Offset: 0x0006E274
		public unsafe Object Data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContourVertex.NativeFieldInfoPtr_Data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContourVertex.NativeFieldInfoPtr_Data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400122D RID: 4653
		private static readonly IntPtr NativeFieldInfoPtr_Position;

		// Token: 0x0400122E RID: 4654
		private static readonly IntPtr NativeFieldInfoPtr_Data;

		// Token: 0x0400122F RID: 4655
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
