using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020005AD RID: 1453
	public class TrackedReference : Object
	{
		// Token: 0x06001E02 RID: 7682 RVA: 0x000605EC File Offset: 0x0005E7EC
		// Note: this type is marked as 'beforefieldinit'.
		static TrackedReference()
		{
			Il2CppClassPointerStore<TrackedReference>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "TrackedReference");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackedReference>.NativeClassPtr);
			TrackedReference.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackedReference>.NativeClassPtr, "m_Ptr");
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x000039F2 File Offset: 0x00001BF2
		public TrackedReference(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x00060628 File Offset: 0x0005E828
		// (set) Token: 0x06001E05 RID: 7685 RVA: 0x00060650 File Offset: 0x0005E850
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackedReference.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackedReference.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x06001E06 RID: 7686 RVA: 0x00060674 File Offset: 0x0005E874
		public static bool operator ==(TrackedReference x, TrackedReference y)
		{
			bool flag = y == null && x == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = y == null;
				if (flag3)
				{
					flag2 = x.m_Ptr == IntPtr.Zero;
				}
				else
				{
					bool flag4 = x == null;
					if (flag4)
					{
						flag2 = y.m_Ptr == IntPtr.Zero;
					}
					else
					{
						flag2 = x.m_Ptr == y.m_Ptr;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06001E07 RID: 7687 RVA: 0x000606E8 File Offset: 0x0005E8E8
		public static bool operator !=(TrackedReference x, TrackedReference y)
		{
			return !(x == y);
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x00060704 File Offset: 0x0005E904
		public override bool Equals(Object o)
		{
			return o.TryCast<TrackedReference>() == this;
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x00060724 File Offset: 0x0005E924
		public override int GetHashCode()
		{
			return (int)this.m_Ptr;
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x00060744 File Offset: 0x0005E944
		public static implicit operator bool(TrackedReference exists)
		{
			return exists != null;
		}

		// Token: 0x040012CA RID: 4810
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;
	}
}
