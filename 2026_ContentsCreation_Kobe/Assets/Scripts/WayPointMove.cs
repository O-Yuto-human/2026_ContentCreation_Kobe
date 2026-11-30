using UnityEngine;
using UnityEngine.AI;

public class WayPointMove : MonoBehaviour
{

    //�`���b�N�|�C���g
    [SerializeField]
    public Transform[] CheckPoints;//�`�F�b�N�|�C���g�̏���z��ŕۊ�(���W�A��]�A�傫��)
    //�����4����̂ŁA�C���X�y�N�^�[��Őݒ肷��

    //�ړ����x
    [SerializeField]
    public float PLAYER_SPEED = 2.0f;//�e�S�[�X�g�̈ړ����x

   
    //���̃`�F�b�N�|�C���g
    private int CurrentPoint = 0;//���ݐi�s���Ă���`�F�b�N�|�C���g


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void ParentMove()
    {
       
        

        if (CheckPoints.Length == 0)//�z�񂪋�ł����
            return;

        //���݂̖ړI�n�ֈړ�
        transform.position = Vector3.MoveTowards(
            transform.position,//���݈ʒu
            CheckPoints[CurrentPoint].position,//�ړI�n
            PLAYER_SPEED * Time.deltaTime//�ړ���
            );

        if (Vector3.Distance(transform.position, CheckPoints[CurrentPoint].position) < 0.1f)//2�_�Ԃ̋����𑪂�A���݂̈ʒu�ƖړI�n�ւ̋�������0.1��菬����������
        {


            CurrentPoint++;

            //�ŏI�`�F�b�N�|�C���g�܂œ��������珉���`�F�b�N�|�C���g�֖߂�A�Ăяz��
            if (CurrentPoint >= CheckPoints.Length)
            {
                CurrentPoint = 0;
            }
        }

        Debug.DrawLine(
            transform.position,
         CheckPoints[CurrentPoint].position,
         Color.red
        );
    }
   
}
