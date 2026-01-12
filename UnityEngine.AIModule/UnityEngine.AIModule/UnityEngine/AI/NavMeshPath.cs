using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.AI
{
	// Token: 0x0200002F RID: 47
	public sealed class NavMeshPath
	{
		// Token: 0x06000098 RID: 152 RVA: 0x0000240C File Offset: 0x0000060C
		public override void Finalize()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00002AA7 File Offset: 0x00000CA7
		public static IntPtr InitializeNavMeshPath()
		{
			return NavMeshPath.InitializeNavMeshPathDelegateField();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002B1B File Offset: 0x00000D1B
		public static void DestroyNavMeshPath(IntPtr ptr)
		{
			NavMeshPath.DestroyNavMeshPathDelegateField(ptr);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00002B2B File Offset: 0x00000D2B
		public int GetCornersNonAlloc([Out] Il2CppStructArray<Vector3> results)
		{
			return NavMeshPath.GetCornersNonAllocDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002B48 File Offset: 0x00000D48
		public Il2CppStructArray<Vector3> CalculateCornersInternal()
		{
			IntPtr intPtr = NavMeshPath.CalculateCornersInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00002B7D File Offset: 0x00000D7D
		public void ClearCornersInternal()
		{
			NavMeshPath.ClearCornersInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000240C File Offset: 0x0000060C
		public void ClearCorners()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000240C File Offset: 0x0000060C
		public void CalculateCorners()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x0000240C File Offset: 0x0000060C
		public Il2CppStructArray<Vector3> corners
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00002B8F File Offset: 0x00000D8F
		public NavMeshPathStatus status
		{
			get
			{
				return NavMeshPath.get_statusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x0400003F RID: 63
		private static readonly NavMeshPath.InitializeNavMeshPathDelegate InitializeNavMeshPathDelegateField = IL2CPP.ResolveICall<NavMeshPath.InitializeNavMeshPathDelegate>("UnityEngine.AI.NavMeshPath::InitializeNavMeshPath");

		// Token: 0x04000040 RID: 64
		private static readonly NavMeshPath.DestroyNavMeshPathDelegate DestroyNavMeshPathDelegateField = IL2CPP.ResolveICall<NavMeshPath.DestroyNavMeshPathDelegate>("UnityEngine.AI.NavMeshPath::DestroyNavMeshPath");

		// Token: 0x04000041 RID: 65
		private static readonly NavMeshPath.GetCornersNonAllocDelegate GetCornersNonAllocDelegateField = IL2CPP.ResolveICall<NavMeshPath.GetCornersNonAllocDelegate>("UnityEngine.AI.NavMeshPath::GetCornersNonAlloc");

		// Token: 0x04000042 RID: 66
		private static readonly NavMeshPath.CalculateCornersInternalDelegate CalculateCornersInternalDelegateField = IL2CPP.ResolveICall<NavMeshPath.CalculateCornersInternalDelegate>("UnityEngine.AI.NavMeshPath::CalculateCornersInternal");

		// Token: 0x04000043 RID: 67
		private static readonly NavMeshPath.ClearCornersInternalDelegate ClearCornersInternalDelegateField = IL2CPP.ResolveICall<NavMeshPath.ClearCornersInternalDelegate>("UnityEngine.AI.NavMeshPath::ClearCornersInternal");

		// Token: 0x04000044 RID: 68
		private static readonly NavMeshPath.get_statusDelegate get_statusDelegateField = IL2CPP.ResolveICall<NavMeshPath.get_statusDelegate>("UnityEngine.AI.NavMeshPath::get_status");

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x060000A4 RID: 164
		private delegate IntPtr InitializeNavMeshPathDelegate();

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x060000A6 RID: 166
		private delegate void DestroyNavMeshPathDelegate(IntPtr ptr);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x060000A8 RID: 168
		private delegate int GetCornersNonAllocDelegate(IntPtr @this, [Out] IntPtr results);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x060000AA RID: 170
		private delegate IntPtr CalculateCornersInternalDelegate(IntPtr @this);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x060000AC RID: 172
		private delegate void ClearCornersInternalDelegate(IntPtr @this);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x060000AE RID: 174
		private delegate NavMeshPathStatus get_statusDelegate(IntPtr @this);
	}
}
